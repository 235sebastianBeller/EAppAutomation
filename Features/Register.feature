Feature: Register
	As a new visitor
	I want to create an account
	So that I can access employee management features

Background:
	Given I navigate to application
	And I click on the Register link

Scenario: Successfully register a new account
	When I register a new account with a unique username
	Then I should see the welcome message for the newly registered user

Scenario: Registration fails when passwords do not match
	When I fill the registration form with mismatched passwords
	Then I should see a registration validation error
