Feature: Allowance Settings
  As a user
  I want to configure how many allowance hours the queue schedules per day
  So that tasks that don't fit are automatically pushed to a later day

Scenario: The daily allowance limit defaults to 8 hours
  When I view the allowance settings
  Then the daily allowance limit is 8 hours

@notInParallel
Scenario: Updating the daily allowance limit
  When I set the daily allowance limit to 4 hours
  Then the daily allowance limit is 4 hours
  And I set the daily allowance limit to 8 hours
