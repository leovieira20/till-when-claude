import { useEffect, useState } from 'react'
import { completeTask, getTaskAllowanceQueue } from '../api/client'
import type { TaskAllowanceQueueResult } from '../api/types'

export function TaskQueuePage() {
  const [queue, setQueue] = useState<TaskAllowanceQueueResult | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [completingTaskId, setCompletingTaskId] = useState<string | null>(null)

  async function loadQueue() {
    try {
      setQueue(await getTaskAllowanceQueue())
      setError(null)
    } catch {
      setError('Failed to load the task allowance queue.')
    }
  }

  useEffect(() => {
    void loadQueue()
  }, [])

  async function handleComplete(taskId: string) {
    setCompletingTaskId(taskId)

    try {
      await completeTask(taskId)
      await loadQueue()
    } catch {
      setError('Failed to complete the task.')
    } finally {
      setCompletingTaskId(null)
    }
  }

  return (
    <section>
      <h1>Task Queue</h1>

      {error && <p className="error">{error}</p>}

      {queue && queue.groups.length === 0 && <p>No pending tasks.</p>}

      {queue?.groups.map((group) => (
        <div key={group.date} className="queue-group">
          <h2>{group.date}</h2>
          <ul>
            {group.tasks.map((task) => (
              <li key={task.taskId}>
                <span className="task-name">{task.name}</span>
                <span className="task-hours">
                  Estimate: {task.estimateHours}h · Allowance: {task.allowanceHours}h · Priority: {task.priority}
                </span>
                <button
                  type="button"
                  onClick={() => handleComplete(task.taskId)}
                  disabled={completingTaskId === task.taskId}
                >
                  {completingTaskId === task.taskId ? 'Completing…' : 'Complete'}
                </button>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </section>
  )
}
