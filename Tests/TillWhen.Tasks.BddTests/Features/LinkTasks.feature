Feature: Link Tasks
  As a user
  I want to link a task to another task as its predecessor or successor
  So that I can track their relationship

Background:
  Given a task named "Design API" exists with an estimate of 2 hours and an allowance of 2 hours
  And a task named "Implement API" exists with an estimate of 4 hours and an allowance of 4 hours

Scenario: Linking a task to another as its predecessor mirrors the inverse relationship
  When I link "Implement API" to "Design API" as a Predecessor
  Then the link is created successfully
  And a TaskLinked event is persisted for the task "Implement API" linking to "Design API" as a Predecessor
  And a TaskLinked event is persisted for the task "Design API" linking to "Implement API" as a Successor

Scenario: Linking the same pair of tasks again is idempotent
  Given "Implement API" has already been linked to "Design API" as a Predecessor
  When I link "Implement API" to "Design API" as a Predecessor
  Then the link is created successfully
  And only one TaskLinked event is persisted for the task "Implement API" linking to "Design API"
