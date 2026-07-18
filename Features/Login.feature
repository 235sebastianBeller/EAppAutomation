Feature: Login
	As a user
	I want to log in with my credentials
	So that I can access my account

Scenario Outline: Show Welcome Message to the registered user
	Given I navigate to application
	And I click login link
	And I enter following login details
		| UserName		| Password	 |
		|  <UserName>   | <Password> |
	When I press the Log In button
	Then I should see the following message "Hello <UserName>!"
Examples:
	| UserName   | Password |
	| admin      | password |

Scenario: Show an error message when login credentials are invalid
	Given I navigate to application
	And I click login link
	And I enter following login details
		| UserName | Password       |
		| admin    | wrong-password |
	When I press the Log In button
	Then I should see the following login error "Invalid login attempt."
