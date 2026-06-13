Feature: Task Allowance Queue
  As a user
  I want to see pending task allowances grouped by the day they were created
  So that I can plan how to spend my time

Scenario: Tasks created today are grouped together in the queue
  Given the following tasks have been created today
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |
  When I view the task allowance queue
  Then the queue contains a group for today with the following tasks
    | Name           | EstimateHours | AllowanceHours |
    | Write proposal | 4             | 2              |
    | Review PR      | 1             | 1              |

Scenario: Completed tasks no longer appear in the queue
  Given a task named "Write proposal" exists with an estimate of 4 hours and an allowance of 2 hours
  And the task "Write proposal" has already been completed
  When I view the task allowance queue
  Then the task allowance queue does not contain a task named "Write proposal"

Scenario: Tasks in the queue are ordered by priority, highest first
  Given the following tasks have been created today
    | Name        | EstimateHours | AllowanceHours | Priority |
    | Low task    | 1             | 1               | 1        |
    | High task   | 1             | 1               | 5        |
    | Medium task | 1             | 1               | 3        |
  When I view the task allowance queue
  Then the task allowance queue lists the following tasks in order
    | Name        |
    | High task   |
    | Medium task |
    | Low task    |

@notInParallel
Scenario: Tasks that exceed the daily allowance limit spill over to the next day
  Given the daily allowance limit is 8 hours
  And the following tasks have been created today
    | Name          | EstimateHours | AllowanceHours | Priority |
    | Morning task  | 6             | 6               | 1000     |
    | Overflow task | 4             | 4               | 999      |
  When I view the task allowance queue
  Then the task allowance queue schedules the following tasks
    | Name          | Day      |
    | Morning task  | Today    |
    | Overflow task | Tomorrow |
