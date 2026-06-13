import { useState } from 'react'
import type { TaskAllowanceQueueItem } from '../api/types'

interface TaskEditDialogProps {
  task: TaskAllowanceQueueItem
  onSave: (values: { name: string; estimateHours: number; allowanceHours: number; priority: number }) => void
  onCancel: () => void
  saving: boolean
}

export function TaskEditDialog({ task, onSave, onCancel, saving }: TaskEditDialogProps) {
  const [name, setName] = useState(task.name)
  const [estimateHours, setEstimateHours] = useState(task.estimateHours)
  const [allowanceHours, setAllowanceHours] = useState(task.allowanceHours)
  const [priority, setPriority] = useState(task.priority)

  function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    onSave({ name, estimateHours, allowanceHours, priority })
  }

  return (
    <div className="dialog-overlay" onClick={onCancel}>
      <div className="dialog" onClick={(event) => event.stopPropagation()}>
        <h2>Edit Task</h2>
        <form onSubmit={handleSubmit}>
          <div className="field">
            <label htmlFor="edit-name">Name</label>
            <input
              id="edit-name"
              type="text"
              value={name}
              onChange={(event) => setName(event.target.value)}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="edit-estimateHours">Estimate (hours)</label>
            <input
              id="edit-estimateHours"
              type="number"
              min={0.5}
              step={0.5}
              value={estimateHours}
              onChange={(event) => setEstimateHours(Number(event.target.value))}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="edit-allowanceHours">Allowance (hours)</label>
            <input
              id="edit-allowanceHours"
              type="number"
              min={0.5}
              step={0.5}
              value={allowanceHours}
              onChange={(event) => setAllowanceHours(Number(event.target.value))}
              required
            />
          </div>

          <div className="field">
            <label htmlFor="edit-priority">Priority</label>
            <input
              id="edit-priority"
              type="number"
              min={0}
              step={1}
              value={priority}
              onChange={(event) => setPriority(Number(event.target.value))}
              required
            />
          </div>

          <div className="dialog-actions">
            <button type="button" className="secondary" onClick={onCancel} disabled={saving}>
              Cancel
            </button>
            <button type="submit" disabled={saving}>
              {saving ? 'Saving…' : 'OK'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
