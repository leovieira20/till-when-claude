import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { completeTask, getAllowanceSettings, getTaskAllowanceQueue, getTaskDetails, updateTask } from '../api/client'
import { loadCachedQueue, reconcilePendingCreatedTasks, removeTaskFromQueue, replaceTaskInQueue, saveCachedAllowanceLimit, saveCachedQueue } from '../api/taskQueueCache'
import type { TaskAllowanceQueueItem, TaskAllowanceQueueResult } from '../api/types'
import { TaskEditDialog } from '../components/TaskEditDialog'

const DEFAULT_QUEUE_POLL_INTERVAL_MS = 1000
const HOURS_PER_DAY = 8

const QUEUE_POLL_INTERVAL_MS = (() => {
  const configured = Number(import.meta.env.VITE_TASK_QUEUE_POLL_INTERVAL_MS)
  return Number.isFinite(configured) && configured > 0 ? configured : DEFAULT_QUEUE_POLL_INTERVAL_MS
})()

function formatEstimateTotal(totalHours: number): string {
  const days = Math.floor(totalHours / HOURS_PER_DAY)
  const hours = totalHours - days * HOURS_PER_DAY

  const parts: string[] = []
  if (days > 0) {
    parts.push(`${days}d`)
  }
  if (hours > 0 || parts.length === 0) {
    parts.push(`${hours}h`)
  }

  return `${parts.join(' ')} (${totalHours}h)`
}

export function TaskQueuePage() {
  const navigate = useNavigate()
  const [queue, setQueue] = useState<TaskAllowanceQueueResult | null>(() => loadCachedQueue())
  const [error, setError] = useState<string | null>(null)
  const [completingTaskId, setCompletingTaskId] = useState<string | null>(null)
  const [editingTask, setEditingTask] = useState<TaskAllowanceQueueItem | null>(null)
  const [saving, setSaving] = useState(false)

  async function loadQueue() {
    try {
      const result = reconcilePendingCreatedTasks(await getTaskAllowanceQueue())
      setQueue(result)
      saveCachedQueue(result)
      setError(null)
    } catch {
      setError('Failed to load the task allowance queue.')
    }
  }

  useEffect(() => {
    void loadQueue()

    getAllowanceSettings()
      .then((settings) => saveCachedAllowanceLimit(settings.dailyAllowanceLimitHours))
      .catch(() => {
        // optimistic bucketing falls back to the default limit; the next poll's
        // server-side result remains the source of truth regardless.
      })

    const intervalId = setInterval(() => {
      void loadQueue()
    }, QUEUE_POLL_INTERVAL_MS)

    return () => clearInterval(intervalId)
  }, [])

  async function handleComplete(taskId: string) {
    setCompletingTaskId(taskId)

    try {
      await completeTask(taskId)

      setQueue((current) => {
        if (!current) {
          return current
        }

        const next = removeTaskFromQueue(current, taskId)
        saveCachedQueue(next)
        return next
      })
    } catch {
      setError('Failed to complete the task.')
    } finally {
      setCompletingTaskId(null)
    }
  }

  async function handleNavigateToTask(taskId: string) {
    try {
      const details = await getTaskDetails(taskId)
      setEditingTask({
        taskId: details.taskId,
        name: details.name,
        estimateHours: details.estimateHours,
        allowanceHours: details.allowanceHours,
        priority: details.priority,
      })
    } catch {
      setError('Failed to load the related task.')
    }
  }

  async function handleSave(values: { name: string; estimateHours: number; allowanceHours: number; priority: number }) {
    if (!editingTask) {
      return
    }

    setSaving(true)

    try {
      const updated = await updateTask(editingTask.taskId, values)

      setQueue((current) => {
        if (!current) {
          return current
        }

        const next = replaceTaskInQueue(current, updated)
        saveCachedQueue(next)
        return next
      })

      setEditingTask(null)
    } catch {
      setError('Failed to update the task.')
    } finally {
      setSaving(false)
    }
  }

  return (
    <section>
      <div className="page-header">
        <h1>Task Queue</h1>
        <button
          type="button"
          className="icon-button"
          onClick={() => navigate('/create')}
          aria-label="Create task"
          title="Create task"
        >
          +
        </button>
      </div>

      {error && <p className="error">{error}</p>}

      {queue && queue.groups.length > 0 && (
        <p className="queue-summary">
          Total estimate: {formatEstimateTotal(
            (() => {
              const seenTaskIds = new Set<string>()
              return queue.groups.reduce((sum, group) => sum + group.tasks.reduce((groupSum, task) => {
                if (seenTaskIds.has(task.taskId)) {
                  return groupSum
                }
                seenTaskIds.add(task.taskId)
                return groupSum + task.estimateHours
              }, 0), 0)
            })(),
          )}
        </p>
      )}

      {queue && queue.groups.length === 0 && <p>No pending tasks.</p>}

      {queue?.groups.map((group) => (
        <div key={group.date} className="queue-group">
          <h2>{group.date}</h2>
          <ul>
            {group.tasks.map((task) => (
              <li key={task.taskId} onClick={() => setEditingTask(task)} className="clickable">
                <span className="task-name">{task.name}</span>
                <span className="task-hours">
                  Estimate: {task.estimateHours}h · Allowance: {task.allowanceHours}h · Priority: {task.priority}
                </span>
                <button
                  type="button"
                  onClick={(event) => {
                    event.stopPropagation()
                    handleComplete(task.taskId)
                  }}
                  disabled={completingTaskId === task.taskId}
                >
                  {completingTaskId === task.taskId ? 'Completing…' : 'Complete'}
                </button>
              </li>
            ))}
          </ul>
        </div>
      ))}

      {editingTask && (
        <TaskEditDialog
          task={editingTask}
          onSave={handleSave}
          onCancel={() => setEditingTask(null)}
          onNavigate={handleNavigateToTask}
          saving={saving}
        />
      )}
    </section>
  )
}
