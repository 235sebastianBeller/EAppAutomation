Feature: Manage Employees
	As an administrator
	I want to create and remove employee records
	So that I can keep the workforce data up to date

Background:
	Given I navigate to application
	And I click login link
	And I enter following login details
		| UserName | Password |
		| admin    | password |
	And I press the Log In button
	And I click on the Employees navigation link

Scenario: Create a new employee and see it in the employee list
	When I create the following new employee
		| Name                      | Age | Salary | DurationWorked | Grade | Email                           |
		| AutomationCreatedEmployee | 29  | 4500   | 10              | 2     | automation.created@example.com  |
	Then the employee "AutomationCreatedEmployee" should appear in the employee list
	And I delete the employee "AutomationCreatedEmployee"
	And the employee "AutomationCreatedEmployee" should no longer appear in the employee list
