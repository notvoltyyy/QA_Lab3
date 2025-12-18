Feature: Booking

@booking
Scenario: Full booking lifecycle
    Given the endpoint is "https://restful-booker.herokuapp.com/auth"
    When I send a POST request with the following data:
    """
    {
        "username" : "admin",
        "password" : "password123"
    }
    """
    Then the response status code should be 200
    And the response should contain an auth token

    Given the endpoint is "https://restful-booker.herokuapp.com/booking"
    When I send a POST request with the following data:
    """
    {
        "firstname" : "Jim",
        "lastname" : "Brown",
        "totalprice" : 111,
        "depositpaid" : true,
        "bookingdates" : {
            "checkin" : "2024-01-01",
            "checkout" : "2024-01-02"
        },
        "additionalneeds" : "Breakfast"
    }
    """
    Then the response status code should be 200
    And the response should contain the booking details

    Given the endpoint is "https://restful-booker.herokuapp.com/booking/{id}"
    When I send a GET request
    Then the response status code should be 200
    And the response should contain the booking details

    Given the endpoint is "https://restful-booker.herokuapp.com/booking/{id}"
    When I send a PUT request with the following data:
    """
    {
        "firstname" : "James",
        "lastname" : "Brown",
        "totalprice" : 111,
        "depositpaid" : true,
        "bookingdates" : {
            "checkin" : "2024-01-01",
            "checkout" : "2024-01-02"
        },
        "additionalneeds" : "Breakfast"
    }
    """
    Then the response status code should be 200
    And the response should contain the updated booking details

    Given the endpoint is "https://restful-booker.herokuapp.com/booking/{id}"
    When I send a DELETE request
    Then the response status code should be 201
