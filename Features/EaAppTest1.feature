Feature: EAAppTest1

A short summary of the feature

@tag1
Scenario: Test login operation of EA Application1
	Given I navigate to application
	And I click login link
	And I enter the following login details
		| UserName | Password |
		| admin    | password |
	Then I see the logout button
