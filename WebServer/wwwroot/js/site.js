// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

function fetchData() {
    const apiUrl = "http://localhost:5150/api/client"

    document.getElementById("connections-table").innerHTML = ''

    const headers = {
        'Content-Type': 'application/json;charset=utf-8'
    }

    const requestOptions = {
        method: 'GET',
        headers: headers,
    }

    fetch(apiUrl, requestOptions)
        .then(response => {
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`)
            }
            return response.json()
        })
        .then(data => {
            if (!Array.isArray(data)) {
                return
            }
            console.log("before foreach")

            data.forEach(value => {
                console.log(value)
                var row = ` <tr>
                                <th scope="row">${value.ipAddress}</th>
                                <td>${value.port}</td>
                                <td>${value.status}</td>
                                <td>${value.jobsDone}</td>
                            </tr> `

                document.getElementById("connections-table").innerHTML += row
            })
        })
        .catch(error => {
            document.getElementById("connections-table").innerHTML = `
                <tr>
                    <td colspan="4" class="text-center text-danger">
                        Error loading data: ${error.message}
                    </td>
                </tr>
            `
        })
}

setInterval(fetchData, 1500)
fetchData()