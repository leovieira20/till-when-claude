import type { TaskAllowanceQueueItem, TaskAllowanceQueueResult } from './types'

const CACHE_KEY = 'tillwhen.taskAllowanceQueue'
const PENDING_CREATED_KEY = 'tillwhen.pendingCreatedTasks'
const ALLOWANCE_LIMIT_KEY = 'tillwhen.dailyAllowanceLimitHours'
const DEFAULT_DAILY_ALLOWANCE_LIMIT_HOURS = 8

export function loadCachedQueue(): TaskAllowanceQueueResult | null {
  try {
    const raw = localStorage.getItem(CACHE_KEY)
    return raw ? (JSON.parse(raw) as TaskAllowanceQueueResult) : null
  } catch {
    return null
  }
}

export function saveCachedQueue(queue: TaskAllowanceQueueResult): void {
  try {
    localStorage.setItem(CACHE_KEY, JSON.stringify(queue))
  } catch {
    // localStorage may be unavailable (e.g. private browsing) - the periodic poll
    // remains the source of truth, so a failed cache write is not fatal.
  }
}

export function loadCachedAllowanceLimit(): number {
  try {
    const raw = localStorage.getItem(ALLOWANCE_LIMIT_KEY)
    const parsed = raw ? Number(raw) : NaN
    return Number.isFinite(parsed) && parsed > 0 ? parsed : DEFAULT_DAILY_ALLOWANCE_LIMIT_HOURS
  } catch {
    return DEFAULT_DAILY_ALLOWANCE_LIMIT_HOURS
  }
}

export function saveCachedAllowanceLimit(dailyAllowanceLimitHours: number): void {
  try {
    localStorage.setItem(ALLOWANCE_LIMIT_KEY, String(dailyAllowanceLimitHours))
  } catch {
    // see saveCachedQueue
  }
}

function formatDate(date: Date): string {
  return date.toISOString().slice(0, 10)
}

/** Re-buckets a priority-ordered task list into date groups using the same
 *  daily-allowance-limit algorithm as the backend's GetTaskAllowanceQueueHandler:
 *  each task's allowance is split across as many days as it takes to cover its
 *  estimate, at most one chunk per day, filling each day's remaining capacity. */
function rebuildQueue(tasks: TaskAllowanceQueueItem[], dailyAllowanceLimitHours: number): TaskAllowanceQueueResult {
  if (tasks.length === 0) {
    return { groups: [] }
  }

  const dayCapacities: number[] = []
  const dayItems: TaskAllowanceQueueItem[][] = []

  function ensureDay(day: number): void {
    while (dayCapacities.length <= day) {
      dayCapacities.push(dailyAllowanceLimitHours)
      dayItems.push([])
    }
  }

  for (const task of tasks) {
    let remainingEstimate = task.estimateHours
    let nextAllowedDay = 0

    while (remainingEstimate > 0) {
      let day = nextAllowedDay
      ensureDay(day)

      while (dayCapacities[day] <= 0) {
        day += 1
        ensureDay(day)
      }

      const allowanceForDay = Math.min(task.allowanceHours, remainingEstimate, dayCapacities[day])

      dayItems[day].push({ ...task, allowanceHours: allowanceForDay })

      dayCapacities[day] -= allowanceForDay
      remainingEstimate -= allowanceForDay
      nextAllowedDay = day + 1
    }
  }

  const today = new Date()

  return {
    groups: dayItems.map((items, index) => ({
      date: formatDate(new Date(today.getTime() + index * 24 * 60 * 60 * 1000)),
      tasks: items,
    })),
  }
}

/** Inserts the task in priority order (descending), matching the backend's
 *  `OrderByDescending(Priority).ThenBy(CreatedAt)` ordering - a higher-priority task
 *  is placed before the first existing task with a lower priority. */
function insertByPriority(tasks: TaskAllowanceQueueItem[], task: TaskAllowanceQueueItem): TaskAllowanceQueueItem[] {
  const insertIndex = tasks.findIndex((existing) => existing.priority < task.priority)

  if (insertIndex === -1) {
    return [...tasks, task]
  }

  return [...tasks.slice(0, insertIndex), task, ...tasks.slice(insertIndex)]
}

/** Flattens the groups back into a single priority-ordered task list, collapsing a
 *  split task's per-day chunks (which share a taskId) back into a single entry so
 *  rebuildQueue doesn't re-split it multiple times. */
function flattenUniqueTasks(queue: TaskAllowanceQueueResult): TaskAllowanceQueueItem[] {
  const seenTaskIds = new Set<string>()
  const tasks: TaskAllowanceQueueItem[] = []

  for (const task of queue.groups.flatMap((group) => group.tasks)) {
    if (seenTaskIds.has(task.taskId)) {
      continue
    }

    seenTaskIds.add(task.taskId)
    tasks.push(task)
  }

  return tasks
}

export function removeTaskFromQueue(queue: TaskAllowanceQueueResult, taskId: string): TaskAllowanceQueueResult {
  const tasks = flattenUniqueTasks(queue).filter((task) => task.taskId !== taskId)
  return rebuildQueue(tasks, loadCachedAllowanceLimit())
}

export function replaceTaskInQueue(queue: TaskAllowanceQueueResult, task: TaskAllowanceQueueItem): TaskAllowanceQueueResult {
  const tasks = flattenUniqueTasks(queue).filter((existing) => existing.taskId !== task.taskId)
  return rebuildQueue(insertByPriority(tasks, task), loadCachedAllowanceLimit())
}

export function addTaskToQueue(queue: TaskAllowanceQueueResult, task: TaskAllowanceQueueItem): TaskAllowanceQueueResult {
  const tasks = flattenUniqueTasks(queue)
  return rebuildQueue(insertByPriority(tasks, task), loadCachedAllowanceLimit())
}

function loadPendingCreatedTasks(): TaskAllowanceQueueItem[] {
  try {
    const raw = localStorage.getItem(PENDING_CREATED_KEY)
    return raw ? (JSON.parse(raw) as TaskAllowanceQueueItem[]) : []
  } catch {
    return []
  }
}

function savePendingCreatedTasks(tasks: TaskAllowanceQueueItem[]): void {
  try {
    localStorage.setItem(PENDING_CREATED_KEY, JSON.stringify(tasks))
  } catch {
    // see saveCachedQueue
  }
}

/** Remembers a just-created task so it survives a poll result that the backend's
 *  async projection hasn't caught up to yet. */
export function addPendingCreatedTask(task: TaskAllowanceQueueItem): void {
  savePendingCreatedTasks([...loadPendingCreatedTasks(), task])
}

/** Re-injects any pending created tasks that a poll result doesn't contain yet, and
 *  forgets pending tasks once the poll confirms them. */
export function reconcilePendingCreatedTasks(queue: TaskAllowanceQueueResult): TaskAllowanceQueueResult {
  const pending = loadPendingCreatedTasks()
  if (pending.length === 0) {
    return queue
  }

  const presentIds = new Set(queue.groups.flatMap((group) => group.tasks.map((task) => task.taskId)))
  const stillPending = pending.filter((task) => !presentIds.has(task.taskId))

  savePendingCreatedTasks(stillPending)

  return stillPending.reduce((acc, task) => addTaskToQueue(acc, task), queue)
}
