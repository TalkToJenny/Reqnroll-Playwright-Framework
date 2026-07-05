Feature: EAAppTest

A short summary of the feature

@tag1
Scenario: Test login operation of EA Application
	Given I navigate to application
	And I click login link
	And I enter the following login details
		| UserName | Password |
		| admin    | password |
	Then I see the logout button


Scenario: Invalid login operation of EA Application
	Given I navigate to application
	And I click login link
	And I enter the following login details
		| UserName | Password |
		| adm1n    | password |
	Then User should be shown the error message "Invalid login attempt."
