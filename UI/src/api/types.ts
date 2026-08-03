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

export type TaskStatus = 'Backlog' | 'InProgress' | 'Done' | 'Blocked' | 'Cancelled'

export type TaskLinkType = 'Predecessor' | 'Successor'

export interface TaskLink {
  taskId: string
  linkType: TaskLinkType
}

export interface TaskLinkDetail {
  taskId: string
  name: string
  linkType: TaskLinkType
}

export interface TaskDetailsResult {
  taskId: string
  name: string
  estimateHours: number
  allowanceHours: number
  priority: number
  links: TaskLinkDetail[]
}

export interface Project {
  projectId: string
  name: string
  createdAt: string
}

export interface GetProjectsResult {
  projects: Project[]
}

export interface CreateProjectRequest {
  name: string
}

export interface CreateProjectResponse {
  projectId: string
  name: string
  createdAt: string
}

export interface BoardTask {
  taskId: string
  name: string
  projectId: string
  status: TaskStatus
  priority: number
  links: TaskLink[]
  blockedReason?: string | null
}

export interface GetBoardTasksResult {
  tasks: BoardTask[]
}

export interface CreateBoardTaskRequest {
  name: string
  projectId: string
  status: TaskStatus
  estimateHours: number
  allowanceHours: number
  priority: number
}

export interface CreateBoardTaskResponse {
  taskId: string
}

export interface UpdateTaskStatusResponse {
  taskId: string
  status: TaskStatus
  blockedReason?: string | null
}
