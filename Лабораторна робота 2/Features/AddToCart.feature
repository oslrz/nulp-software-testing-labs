Feature: Add products to the SauceDemo cart
  A standard shopper can add a product from the inventory and find it in the cart.

  Scenario Outline: Add one product from the inventory
    Given I sign in to SauceDemo as a standard shopper
    When I add "<product>" to the cart
    Then the cart badge shows 1 item
    And the cart contains exactly one "<product>" with the inventory price

    Examples:
      | product                   |
      | Sauce Labs Backpack       |
      | Sauce Labs Bike Light     |
