import { useState } from 'react'
import type { BoardTask } from '../api/types'

interface BlockTaskDialogProps {
  task: BoardTask
  onConfirm: (reason: string) => void
  onCancel: () => void
  blocking: boolean
}

export function BlockTaskDialog({ task, onConfirm, onCancel, blocking }: BlockTaskDialogProps) {
  const [reason, setReason] = useState('')

  function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const trimmed = reason.trim()
    if (!trimmed) {
      return
    }
    onConfirm(trimmed)
  }

  return (
    <div className="dialog-overlay" onClick={onCancel}>
      <div className="dialog" onClick={(event) => event.stopPropagation()}>
        <h2>Block "{task.name}"</h2>
        <form onSubmit={handleSubmit}>
          <div className="field">
            <label htmlFor="block-reason">Reason</label>
            <input
              id="block-reason"
              type="text"
              value={reason}
              onChange={(event) => setReason(event.target.value)}
              autoFocus
              required
            />
          </div>

          <div className="dialog-actions">
            <button type="button" className="secondary" onClick={onCancel} disabled={blocking}>
              Cancel
            </button>
            <button type="submit" disabled={blocking || !reason.trim()}>
              {blocking ? 'Blocking…' : 'Block'}
            </button>
          </div>
        </form>
      </div>
    </div>
  )
}
