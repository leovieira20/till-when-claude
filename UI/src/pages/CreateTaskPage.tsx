import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { createTask } from '../api/client'

export function CreateTaskPage() {
  const navigate = useNavigate()
  const [name, setName] = useState('')
  const [estimateHours, setEstimateHours] = useState(8)
  const [allowanceHours, setAllowanceHours] = useState(8)
  const [priority, setPriority] = useState(0)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError(null)
    setSubmitting(true)

    try {
      await createTask({ name, estimateHours, allowanceHours, priority })
      navigate('/')
    } catch {
      setError('Failed to create task. Please try again.')
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <section>
      <h1>Create Task</h1>
      <form onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="name">Name</label>
          <input
            id="name"
            type="text"
            value={name}
            onChange={(event) => setName(event.target.value)}
            required
          />
        </div>

        <div className="field">
          <label htmlFor="estimateHours">Estimate (hours)</label>
          <input
            id="estimateHours"
            type="number"
            min={0}
            step={0.5}
            value={estimateHours}
            onChange={(event) => setEstimateHours(Number(event.target.value))}
            required
          />
        </div>

        <div className="field">
          <label htmlFor="allowanceHours">Allowance (hours)</label>
          <input
            id="allowanceHours"
            type="number"
            min={0}
            step={0.5}
            value={allowanceHours}
            onChange={(event) => setAllowanceHours(Number(event.target.value))}
            required
          />
        </div>

        <div className="field">
          <label htmlFor="priority">Priority</label>
          <input
            id="priority"
            type="number"
            min={0}
            step={1}
            value={priority}
            onChange={(event) => setPriority(Number(event.target.value))}
            required
          />
        </div>

        {error && <p className="error">{error}</p>}

        <button type="submit" disabled={submitting}>
          {submitting ? 'Creating…' : 'Create Task'}
        </button>
      </form>
    </section>
  )
}
