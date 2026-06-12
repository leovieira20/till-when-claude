import { NavLink, Route, Routes } from 'react-router-dom'
import './App.css'
import { CreateTaskPage } from './pages/CreateTaskPage'
import { TaskQueuePage } from './pages/TaskQueuePage'

function App() {
  return (
    <div className="app">
      <header className="app-header">
        <h1 className="app-title">TillWhen</h1>
        <nav>
          <NavLink to="/" end>
            Task Queue
          </NavLink>
          <NavLink to="/create">Create Task</NavLink>
        </nav>
      </header>

      <main>
        <Routes>
          <Route path="/" element={<TaskQueuePage />} />
          <Route path="/create" element={<CreateTaskPage />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
