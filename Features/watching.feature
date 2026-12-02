@watching
Feature: My List and playback
  As a viewer
  I want to save titles and resume where I stopped
  So that watching fits around my day

  Background:
    Given I open the streaming app

  Scenario: Adding a title to My List shows it there
    When I open the title "The Last Ledger"
    And I toggle the title in My List
    Then the My List button reads "Remove from My List"
    And the My List badge shows 1
    And My List contains:
      | The Last Ledger |

  Scenario: Removing a title from My List empties it
    When I open the title "The Last Ledger"
    And I toggle the title in My List
    And I toggle the title in My List
    Then the My List button reads "Add to My List"
    And My List is empty

  Scenario: Stopping playback saves the position to Continue watching
    When I open the title "Monsoon Heist"
    And I play the title and stop at 40 percent
    Then the detail message is "Saved at 40%."
    And Continue watching shows "Monsoon Heist" at "40%"

  Scenario: Finishing a title removes it from Continue watching
    When I open the title "Zero Hour"
    And I play the title and stop at 100 percent
    Then the detail message is "Finished. Removed from Continue watching."
    And Continue watching is empty
