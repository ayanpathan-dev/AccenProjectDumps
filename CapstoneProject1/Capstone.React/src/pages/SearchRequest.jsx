import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function SearchRequest() {

    const navigate = useNavigate();

    const [searchUserName, setSearchUserName] = useState("");
    const [requests, setRequests] = useState([]);
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

    const handleSearch = async (e) => {

        e.preventDefault();

        setError("");
        setRequests([]);

        if (!searchUserName.trim()) {
            setError("Please enter a username.");
            return;
        }

        try {

            setLoading(true);

            const response = await api.get(
                "/ITSRPAPI/GetRequestByuserName",
                {
                    params: {
                        userName: searchUserName
                    }
                }
            );

            setRequests(response.data);

        } catch (err) {

            console.error(err);

            if (err.response?.status === 404) {
                setError("No requests found for this user.");
            } else {
                setError("Unable to search service requests.");
            }

        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="search-page">

            <header className="app-header">
                <h1>IT Service Portal</h1>
                <p>Search Service Requests</p>
            </header>

            <main className="search-container">

                <div className="search-header">

                    <h2>Search Requests</h2>

                    <button
                        className="secondary-button"
                        onClick={() => navigate("/admin")}
                    >
                        ← Back to Admin
                    </button>

                </div>

                <form
                    onSubmit={handleSearch}
                    className="search-form-page"
                >

                    <div className="form-group">

                        <label>
                            Requester Username
                        </label>

                        <input
                            type="text"
                            value={searchUserName}
                            onChange={(e) =>
                                setSearchUserName(e.target.value)
                            }
                            placeholder="Enter username"
                        />

                    </div>

                    <button
                        type="submit"
                        className="primary-button"
                    >
                        Search
                    </button>

                </form>

                {error && (
                    <p className="error-message">
                        {error}
                    </p>
                )}

                {loading && (
                    <p className="loading-message">
                        Searching...
                    </p>
                )}

                {requests.length > 0 && (

                    <div className="search-results">

                        <h3>
                            Search Results
                        </h3>

                        <div className="table-container">

                            <table className="request-table">

                                <thead>

                                    <tr>
                                        <th>Request ID</th>
                                        <th>Description</th>
                                        <th>Requested By</th>
                                        <th>Creation Date</th>
                                        <th>Status</th>
                                    </tr>

                                </thead>

                                <tbody>

                                    {requests.map((request) => (

                                        <tr key={request.requestId}>

                                            <td>
                                                {request.requestId}
                                            </td>

                                            <td>
                                                {request.description}
                                            </td>

                                            <td>
                                                {request.raisedBy}
                                            </td>

                                            <td>
                                                {new Date(
                                                    request.raisedOn
                                                ).toLocaleString()}
                                            </td>

                                            <td>

                                                <span
                                                    className={
                                                        request.status?.description === "Closed"
                                                            ? "status-closed"
                                                            : "status-new"
                                                    }
                                                >
                                                    {request.status?.description}
                                                </span>

                                            </td>

                                        </tr>

                                    ))}

                                </tbody>

                            </table>

                        </div>

                    </div>
                )}

            </main>

            <footer className="app-footer">
                Copyright © 2025 Accenture. All rights reserved.
            </footer>

        </div>
    );
}

export default SearchRequest;