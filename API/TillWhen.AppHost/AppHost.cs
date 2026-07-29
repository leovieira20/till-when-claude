var builder = DistributedApplication.CreateBuilder(args);

// ---------------------------------------------------------------------
// Postgres - must match TillWhen.Api.Configuration.PersistenceExtensions.DatabaseConnectionName
// ---------------------------------------------------------------------
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume();

var tillwhendb = postgres.AddDatabase("tillwhendb");

// ---------------------------------------------------------------------
// Grafana Alloy - receives OTLP from the Api/UI and fans out to both
// Grafana (otel-lgtm) and SigNoz.
// ---------------------------------------------------------------------
var alloy = builder.AddContainer("alloy", "grafana/alloy")
    .WithBindMount("../../observability/alloy/config.alloy", "/etc/alloy/config.alloy", isReadOnly: true)
    .WithArgs(
        "run",
        "--server.http.listen-addr=0.0.0.0:12345",
        "--storage.path=/var/lib/alloy/data",
        "/etc/alloy/config.alloy")
    .WithEndpoint(targetPort: 4317, scheme: "http", name: "otlp-grpc")
    .WithHttpEndpoint(targetPort: 4318, name: "otlp-http")
    .WithHttpEndpoint(targetPort: 12345, name: "ui");

// ---------------------------------------------------------------------
// Grafana otel-lgtm (Grafana + Loki + Tempo + Mimir/Prometheus, all-in-one)
// ---------------------------------------------------------------------
var grafanaLgtm = builder.AddContainer("grafana-lgtm", "grafana/otel-lgtm")
    .WithHttpEndpoint(targetPort: 3000, name: "http")
    .WithEndpoint(targetPort: 4317, scheme: "http", name: "otlp-grpc")
    .WithHttpEndpoint(targetPort: 4318, name: "otlp-http");

// ---------------------------------------------------------------------
// SigNoz stack (zookeeper, clickhouse, schema migrators, query-service,
// alertmanager, frontend, otel-collector)
// ---------------------------------------------------------------------
var zookeeper = builder.AddContainer("zookeeper-1", "bitnamilegacy/zookeeper", "3.7.1")
    .WithEnvironment("ALLOW_ANONYMOUS_LOGIN", "yes")
    .WithEnvironment("ZOO_SERVER_ID", "1")
    .WithEnvironment("ZOO_AUTOPURGE_INTERVAL", "1")
    .WithVolume("tillwhen-zookeeper-data", "/bitnami/zookeeper")
    .WithEndpoint(targetPort: 2181)
    .WithLifetime(ContainerLifetime.Persistent);

var clickhouse = builder.AddContainer("clickhouse", "clickhouse/clickhouse-server", "24.1.2-alpine")
    .WithBindMount("../../observability/signoz/clickhouse-config.xml", "/etc/clickhouse-server/config.xml", isReadOnly: true)
    .WithBindMount("../../observability/signoz/clickhouse-users.xml", "/etc/clickhouse-server/users.xml", isReadOnly: true)
    .WithBindMount("../../observability/signoz/custom-function.xml", "/etc/clickhouse-server/custom-function.xml", isReadOnly: true)
    .WithBindMount("../../observability/signoz/clickhouse-cluster.xml", "/etc/clickhouse-server/config.d/cluster.xml", isReadOnly: true)
    .WithVolume("tillwhen-clickhouse-data", "/var/lib/clickhouse")
    .WithEndpoint(targetPort: 9000, name: "tcp")
    .WithHttpEndpoint(targetPort: 8123, name: "http")
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitFor(zookeeper);

var schemaMigratorSync = builder.AddContainer("otel-migrator-sync", "signoz/signoz-schema-migrator", "0.111.16")
    .WithArgs("sync", "--dsn=tcp://clickhouse:9000", "--up=")
    .WaitFor(clickhouse);

var schemaMigratorAsync = builder.AddContainer("otel-migrator-async", "signoz/signoz-schema-migrator", "0.111.16")
    .WithArgs("async", "--dsn=tcp://clickhouse:9000", "--up=")
    .WaitForCompletion(schemaMigratorSync);

var querySvc = builder.AddContainer("query-service", "signoz/query-service", "0.64.0")
    .WithArgs("-config=/root/config/prometheus.yml", "--use-logs-new-schema=true", "--use-trace-new-schema=true")
    .WithBindMount("../../observability/signoz/prometheus.yml", "/root/config/prometheus.yml", isReadOnly: true)
    .WithBindMount("../../observability/signoz/alerts.yml", "/root/config/alerts.yml", isReadOnly: true)
    .WithVolume("tillwhen-signoz-data", "/var/lib/signoz")
    .WithEnvironment("ClickHouseUrl", "tcp://clickhouse:9000")
    .WithEnvironment("ALERTMANAGER_API_PREFIX", "http://alertmanager:9093/api/")
    .WithEnvironment("SIGNOZ_LOCAL_DB_PATH", "/var/lib/signoz/signoz.db")
    .WithEnvironment("STORAGE", "clickhouse")
    .WithEnvironment("GODEBUG", "netdns=go")
    .WithEnvironment("TELEMETRY_ENABLED", "false")
    .WithEnvironment("DEPLOYMENT_TYPE", "docker-standalone-amd")
    .WithHttpEndpoint(targetPort: 8080, name: "http")
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitForCompletion(schemaMigratorSync);

var alertmanager = builder.AddContainer("alertmanager", "signoz/alertmanager", "0.23.7")
    .WithArgs("--queryService.url=http://query-service:8085", "--storage.path=/data")
    .WithVolume("tillwhen-alertmanager-data", "/data")
    .WithEndpoint(targetPort: 9093)
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitFor(querySvc);

var signozFrontend = builder.AddContainer("frontend", "signoz/frontend", "0.64.0")
    .WithBindMount("../../observability/signoz/nginx-config.conf", "/etc/nginx/conf.d/default.conf", isReadOnly: true)
    .WithHttpEndpoint(targetPort: 3301, name: "http")
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitFor(querySvc)
    .WaitFor(alertmanager);

var signozOtelCollector = builder.AddContainer("signoz-otel-collector", "signoz/signoz-otel-collector", "0.111.16")
    .WithArgs("--config=/etc/otel-collector-config.yaml")
    .WithBindMount("../../observability/signoz/otel-collector-config.yaml", "/etc/otel-collector-config.yaml", isReadOnly: true)
    .WithEnvironment("LOW_CARDINAL_EXCEPTION_GROUPING", "false")
    .WithEndpoint(targetPort: 4317, scheme: "http", name: "otlp-grpc")
    .WithHttpEndpoint(targetPort: 4318, name: "otlp-http")
    .WithLifetime(ContainerLifetime.Persistent)
    .WaitForCompletion(schemaMigratorSync)
    .WaitFor(querySvc);

// ---------------------------------------------------------------------
// Allure report server - watches the BDD test project's allure-results folder
// ---------------------------------------------------------------------
var allure = builder.AddContainer("allure", "frankescobar/allure-docker-service")
    .WithBindMount("../../Tests/TillWhen.Tasks.BddTests/allure-results", "/app/allure-results")
    .WithEnvironment("CHECK_RESULTS_EVERY_SECONDS", "1")
    .WithEnvironment("KEEP_HISTORY", "1")
    .WithHttpEndpoint(targetPort: 5050, name: "http")
    .WithLifetime(ContainerLifetime.Persistent);

// ---------------------------------------------------------------------
// Api
// ---------------------------------------------------------------------
var api = builder.AddProject<Projects.TillWhen_Api>("api")
    .WithReference(tillwhendb)
    .WaitFor(tillwhendb)
    .WithEnvironment("OTEL_EXPORTER_OTLP_ENDPOINT", alloy.GetEndpoint("otlp-grpc"))
    .WithEnvironment("OTEL_EXPORTER_OTLP_PROTOCOL", "grpc")
    // launchSettings.json pins these ports for standalone `dotnet run`; clear them here so
    // DCP assigns and proxies a free host port instead of reusing the fixed dev-profile ports.
    .WithEndpoint("http", e => e.Port = null, createIfNotExists: true)
    .WithEndpoint("https", e => e.Port = null, createIfNotExists: true)
    .WithExternalHttpEndpoints()
    .WaitFor(alloy);

// ---------------------------------------------------------------------
// UI - React + TypeScript + Vite
// ---------------------------------------------------------------------
var ui = builder.AddExecutable("ui", "npm", "../../UI", ["run", "dev"])
    .WithHttpEndpoint(targetPort: 5174, env: "PORT")
    .WithEnvironment("VITE_API_BASE_URL", api.GetEndpoint("http"))
    .WithEnvironment("VITE_OTEL_EXPORTER_OTLP_ENDPOINT", alloy.GetEndpoint("otlp-http"))
    .WithExternalHttpEndpoints()
    .WaitFor(api);

builder.Build().Run();
