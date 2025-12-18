Feature: JSONPlaceholder

@posts
Scenario: Full posts lifecycle
    Given the endpoint is "https://jsonplaceholder.typicode.com/posts"
    When I send a POST request with the following data:
    """
    {
        "title": "foo",
        "body": "bar",
        "userId": 1
    }
    """
    Then the response status code should be 201

    Given the endpoint is "https://jsonplaceholder.typicode.com/posts/1"
    When I send a GET request
    Then the response status code should be 200

    Given the endpoint is "https://jsonplaceholder.typicode.com/posts/1"
    When I send a PUT request with the following data:
    """
    {
        "id": 1,
        "title": "foo",
        "body": "bar",
        "userId": 1
    }
    """
    Then the response status code should be 200

    Given the endpoint is "https://jsonplaceholder.typicode.com/posts/1"
    When I send a DELETE request
    Then the response status code should be 200
