@downloads
Feature: Offline downloads
  As a viewer
  I want to download titles within my plan's allowance
  So that I can watch without a connection

  Background:
    Given I open the streaming app

  Scenario: Downloads are not available on the Basic plan
    When I open the title "Monsoon Heist"
    Then the download button reads "Downloads need Standard or Premium"
    And the download button is disabled
    And the Downloads tab says "The Basic plan does not include downloads."

  Scenario: The Standard plan allows two downloads and refuses a third
    When I choose the "Standard" plan
    And I open the title "Monsoon Heist"
    And I download the title
    Then the detail message is "Downloaded Monsoon Heist (1 of 2)."
    And the download button reads "Downloaded"
    When I open the title "Zero Hour"
    And I download the title
    Then the detail message is "Downloaded Zero Hour (2 of 2)."
    And the Downloads badge shows 2
    When I open the title "The Last Ledger"
    And I download the title
    Then the detail message is "Download limit reached for the Standard plan (2)."
    And Downloads contains:
      | Monsoon Heist |
      | Zero Hour     |

  Scenario: A download can be removed from the Downloads tab
    When I choose the "Standard" plan
    And I open the title "Monsoon Heist"
    And I download the title
    And I remove "Monsoon Heist" from Downloads
    Then Downloads is empty
    And the Downloads badge shows 0
    And the Downloads tab says "0 of 2 downloads used on the Standard plan."

  Scenario: A Premium title cannot be downloaded on the Standard plan
    When I choose the "Standard" plan
    And I open the title "Orbit Station"
    Then the download button is disabled
    When I choose the "Premium" plan
    And I open the title "Orbit Station"
    Then the download button is enabled
    And the download button reads "Download for offline"
