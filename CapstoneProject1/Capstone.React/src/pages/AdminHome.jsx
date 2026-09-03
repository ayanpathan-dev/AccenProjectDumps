import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function AdminHome() {
    const navigate = useNavigate();

    const [requests, setRequests] = useState([]);
    const [searchUserName, setSearchUserName] = useState("");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    const user = JSON.parse(localStorage.getItem("user"));

    useEffect(() => {
        loadAllRequests();
    }, []);

    // Get all requests
    const loadAllRequests = async () => {
        try {
            setLoading(true);
            setError("");

            const response = await api.get(
                "/ITSRPAPI/GetAllRequest"
            );

            setRequests(response.data);

        } catch (err) {
            console.error(err);

            if (err.response?.status === 404) {
                setRequests([]);
                setError("No service requests found.");
            } else {
                setError(
                    "Unable to load service requests."
                );
            }
        } finally {
            setLoading(false);
        }
    };

    // Search by requester username
    const handleSearch = async (e) => {
        e.preventDefault();

        setError("");
        setMessage("");

        if (!searchUserName.trim()) {
            loadAllRequests();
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
                setRequests([]);
                setError(
                    "No requests found for this user."
                );
            } else {
                setError(
                    "Unable to search service requests."
                );
            }
        } finally {
            setLoading(false);
        }
    };

    // Close request
    const handleClose = async (id) => {

        const confirmed = window.confirm(
            "Are you sure you want to close this service request?"
        );

        if (!confirmed) {
            return;
        }

        try {

            await api.get(
                "/ITSRPAPI/CloseRequest",
                {
                    params: {
                        id: id
                    }
                }
            );

            setMessage(
                "Service request closed successfully."
            );

            // Refresh the list
            if (searchUserName.trim()) {
                const response = await api.get(
                    "/ITSRPAPI/GetRequestByuserName",
                    {
                        params: {
                            userName: searchUserName
                        }
                    }
                );

                setRequests(response.data);
            } else {
                await loadAllRequests();
            }

        } catch (err) {
            console.error(err);

            if (typeof err.response?.data === "string") {
                setError(err.response.data);
            } else {
                setError(
                    "Unable to close service request."
                );
            }
        }
    };

    const handleLogout = () => {
        localStorage.removeItem("user");
    localStorage.removeItem("token");

    navigate("/");
    };

    return (
    <div className="admin-page">

        <header className="app-header">
            <h1>IT Service Portal</h1>
            <p>Your One Stop Website For All Service Requests</p>
        </header>

        <main className="home-container">

            {/* Welcome Section */}

            <div className="top-section">

                <div>
                    <h2>Welcome, {user?.userName}</h2>
                    <p>Admin Dashboard</p>
                </div>


       <button
    className="search-request-button"
    onClick={() => navigate("/admin/search")}
>
    Search Requests
</button>

                <button
                    className="logout-button"
                    onClick={handleLogout}
                >
                    Logout
                </button>

            </div>

            

            {/* Messages */}

            {error && (
                <p className="error-message">
                    {error}
                </p>
            )}

            {message && (
                <p className="success-message">
                    {message}
                </p>
            )}

            {/* Requests */}

            <div className="requests-section">

                <h3>Service Requests</h3>

                {loading ? (
                    <p className="loading-message">
                        Loading...
                    </p>

                ) : requests.length === 0 ? (

                    <p className="no-request-message">
                        No service requests found.
                    </p>

                ) : (

                    <div className="table-container">

                        <table className="request-table">

                            <thead>
                                <tr>
                                    <th>Request ID</th>
                                    <th>Description</th>
                                    <th>Requested By</th>
                                    <th>Creation Date</th>
                                    <th>Status</th>
                                    <th>Action</th>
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

                                        <td>

                                            {request.status?.description === "New" && (
                                                <button
                                                    className="close-button"
                                                    onClick={() =>
                                                        handleClose(
                                                            request.requestId
                                                        )
                                                    }
                                                >
                                                    Close Request
                                                </button>
                                            )}

                                            {request.status?.description === "Closed" && (
                                                <span className="closed-text">
                                                    Closed
                                                </span>
                                            )}

                                        </td>

                                    </tr>

                                ))}

                            </tbody>

                        </table>

                    </div>
                )}

            </div>

        </main>

        <footer className="app-footer">
            Copyright © 2025 Accenture. All rights reserved.
        </footer>

    </div>
);
}

export default AdminHome;