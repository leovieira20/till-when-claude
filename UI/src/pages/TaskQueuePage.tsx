import { useEffect, useState } from 'react'
import { completeTask, getTaskAllowanceQueue, updateTask } from '../api/client'
import type { TaskAllowanceQueueItem, TaskAllowanceQueueResult } from '../api/types'
import { TaskEditDialog } from '../components/TaskEditDialog'

export function TaskQueuePage() {
  const [queue, setQueue] = useState<TaskAllowanceQueueResult | null>(null)
  const [error, setError] = useState<string | null>(null)
  const [completingTaskId, setCompletingTaskId] = useState<string | null>(null)
  const [editingTask, setEditingTask] = useState<TaskAllowanceQueueItem | null>(null)
  const [saving, setSaving] = useState(false)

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

  async function handleSave(values: { name: string; estimateHours: number; allowanceHours: number; priority: number }) {
    if (!editingTask) {
      return
    }

    setSaving(true)

    try {
      await updateTask(editingTask.taskId, values)
      await loadQueue()
      setEditingTask(null)
    } catch {
      setError('Failed to update the task.')
    } finally {
      setSaving(false)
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
          saving={saving}
        />
      )}
    </section>
  )
}
