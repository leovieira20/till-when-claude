export interface CreateTaskRequest {
  name: string
  estimateHours: number
  allowanceHours: number
  priority: number
}

export interface CreateTaskResponse {
  taskId: string
}

export interface UpdateTaskRequest {
  name: string
  estimateHours: number
  allowanceHours: number
  priority: number
}

export interface UpdateTaskResponse {
  taskId: string
  name: string
  estimateHours: number
  allowanceHours: number
  priority: number
}

export interface TaskAllowanceQueueItem {
  taskId: string
  name: string
  estimateHours: number
  allowanceHours: number
  priority: number
}

export interface TaskAllowanceQueueGroup {
  date: string
  tasks: TaskAllowanceQueueItem[]
}

export interface TaskAllowanceQueueResult {
  groups: TaskAllowanceQueueGroup[]
}

export interface AllowanceSettingsResult {
  dailyAllowanceLimitHours: number
}

export interface UpdateAllowanceSettingsRequest {
  dailyAllowanceLimitHours: number
}

export interface UpdateAllowanceSettingsResponse {
  dailyAllowanceLimitHours: number
}
