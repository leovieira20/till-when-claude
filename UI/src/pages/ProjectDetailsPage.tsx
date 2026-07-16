import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { getBoardTasks, getProjects } from '../api/client'
import type { BoardTask, Project, TaskStatus } from '../api/types'

const STATUS_LABELS: Record<TaskStatus, string> = {
  Backlog: 'Backlog',
  InProgress: 'In Progress',
  Done: 'Done',
}

export function ProjectDetailsPage() {
  const { projectId } = useParams<{ projectId: string }>()
  const navigate = useNavigate()
  const [project, setProject] = useState<Project | null>(null)
  const [tasks, setTasks] = useState<BoardTask[]>([])
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!projectId) {
      return
    }

    Promise.all([getProjects(), getBoardTasks()])
      .then(([projectsResult, tasksResult]) => {
        setProject(projectsResult.projects.find((p) => p.projectId === projectId) ?? null)
        setTasks(tasksResult.tasks.filter((t) => t.projectId === projectId))
      })
      .catch(() => setError('Failed to load the project.'))
  }, [projectId])

  if (error) {
    return <p className="error">{error}</p>
  }

  if (!project) {
    return <p>Loading…</p>
  }

  return (
    <section>
      <div className="page-header">
        <h1>{project.name}</h1>
      </div>

      <p className="task-hours">Created: {new Date(project.createdAt).toLocaleDateString()}</p>

      <h2>Tasks</h2>

      {tasks.length === 0 && <p>No tasks in this project.</p>}

      <div className="queue-group">
        <ul>
          {tasks.map((task) => (
            <li
              key={task.taskId}
              className="clickable"
              onClick={() => navigate(`/projects/${projectId}/tasks/${task.taskId}`)}
            >
              <span className="task-name">{task.name}</span>
              <span className="task-hours">
                {STATUS_LABELS[task.status]} · Priority: {task.priority}
              </span>
            </li>
          ))}
        </ul>
      </div>
    </section>
  )
}
