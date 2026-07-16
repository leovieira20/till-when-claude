import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getBoardTasks, getTaskDetails } from '../api/client'
import type { BoardTask, TaskDetailsResult } from '../api/types'

export function TaskDetailsPage() {
  const { projectId, taskId } = useParams<{ projectId: string; taskId: string }>()
  const navigate = useNavigate()
  const [details, setDetails] = useState<TaskDetailsResult | null>(null)
  const [tasksById, setTasksById] = useState<Map<string, BoardTask>>(new Map())
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!taskId) {
      return
    }

    setDetails(null)

    Promise.all([getTaskDetails(taskId), getBoardTasks()])
      .then(([taskDetails, boardTasks]) => {
        setDetails(taskDetails)
        setTasksById(new Map(boardTasks.tasks.map((t) => [t.taskId, t])))
      })
      .catch(() => setError('Failed to load the task.'))
  }, [taskId])

  if (error) {
    return <p className="error">{error}</p>
  }

  if (!details) {
    return <p>Loading…</p>
  }

  const status = tasksById.get(details.taskId)?.status

  return (
    <section>
      <div className="page-header">
        <h1>{details.name}</h1>
      </div>

      {projectId && (
        <p>
          <a onClick={() => navigate(`/projects/${projectId}`)} className="clickable">
            &larr; Back to project
          </a>
        </p>
      )}

      <p className="task-hours">
        {status && <>Status: {status} · </>}
        Estimate: {details.estimateHours}h · Allowance: {details.allowanceHours}h · Priority: {details.priority}
      </p>

      <h2>Related Tasks</h2>

      {details.links.length === 0 && <p>No related tasks.</p>}

      {details.links.length > 0 && (
        <div className="queue-group">
          <ul>
            {details.links.map((link) => {
              const relatedProjectId = tasksById.get(link.taskId)?.projectId
              return (
                <li
                  key={link.taskId}
                  className="clickable"
                  onClick={() =>
                    navigate(relatedProjectId ? `/projects/${relatedProjectId}/tasks/${link.taskId}` : `/projects`)
                  }
                >
                  <span className="task-name">{link.name}</span>
                  <span className="task-hours">{link.linkType}</span>
                </li>
              )
            })}
          </ul>
        </div>
      )}
    </section>
  )
}
