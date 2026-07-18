Feature: Display Home Page Info
	As a user,
	I want to view the homepage information
	So that I can quickly understand the website's purpose
	And key details

Background:
	Given I navigate to application

Scenario: Display About Page Information
	When I click on the "About" navigation link
	Then I should see the About page hero title
	And I should see the "Our Mission" section
	And I should see the following value card titles
		| ValueTitle  |
		| Excellence  |
		| Community   |
		| Quality     |
		| Passion     |

Scenario: Display Workforce Dashboard Information
	When I click on the "Dashboard" navigation link
	Then I should see the "Workforce Dashboard" heading
	And the dashboard total employees count should match the employee list
