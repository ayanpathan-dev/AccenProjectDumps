import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import api from "../services/api";

function DeleteRequest() {
    const { id } = useParams();
    const navigate = useNavigate();

    const [request, setRequest] = useState(null);
    const [loading, setLoading] = useState(true);
    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    useEffect(() => {
        loadRequest();
    }, [id]);

    const loadRequest = async () => {
        try {
            const response = await api.get(
                "/ITSRPAPI/GetRequestById",
                {
                    params: {
                        reqId: id
                    }
                }
            );

            if (!response.data) {
                setError("Service request not found.");
                return;
            }

            setRequest(response.data);

        } catch (err) {
            console.error(err);
            setError("Unable to load service request.");
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async () => {

        const confirmed = window.confirm(
            "Are you sure you want to delete this service request?"
        );

        if (!confirmed) {
            return;
        }

        try {
            await api.get(
                "/ITSRPAPI/Delete",
                {
                    params: {
                        id: id
                    }
                }
            );

            setMessage(
                "Service request deleted successfully."
            );

        } catch (err) {
            console.error(err);

            if (typeof err.response?.data === "string") {
                setError(err.response.data);
            } else {
                setError(
                    "Unable to delete service request."
                );
            }
        }
    };

    if (loading) {
        return <p>Loading...</p>;
    }

    return (
    <div className="delete-page">

        <header className="app-header">
            <h1>IT Service Portal</h1>
            <p>Delete Service Request</p>
        </header>

        <main className="delete-container">

            <div className="delete-card">

                <div className="delete-title">

                    <div>
                        <h2>Delete Service Request</h2>
                        <p>
                            Review the request before deleting it.
                        </p>
                    </div>

                    <button
                        type="button"
                        className="back-button"
                        onClick={() => navigate("/user")}
                    >
                        Back to Requests
                    </button>

                </div>

                {error && (
                    <p className="error-message">
                        {error}
                    </p>
                )}

                {message ? (

                    <div className="delete-success">

                        <p className="success-message">
                            {message}
                        </p>

                        <button
                            type="button"
                            className="primary-button"
                            onClick={() => navigate("/user")}
                        >
                            Back to Requests
                        </button>

                    </div>

                ) : request ? (

                    <div>

                        <div className="delete-form">

                            <div className="form-group">
                                <label>Request ID</label>

                                <input
                                    type="text"
                                    value={request.requestId}
                                    readOnly
                                />
                            </div>

                            <div className="form-group">
                                <label>Raised By</label>

                                <input
                                    type="text"
                                    value={request.raisedBy}
                                    readOnly
                                />
                            </div>

                            <div className="form-group">
                                <label>Description</label>

                                <input
                                    type="text"
                                    value={request.description}
                                    readOnly
                                />
                            </div>

                            <div className="form-group">
                                <label>Creation Date</label>

                                <input
                                    type="text"
                                    value={
                                        new Date(
                                            request.raisedOn
                                        ).toLocaleString()
                                    }
                                    readOnly
                                />
                            </div>

                            <div className="form-group">
                                <label>Status</label>

                                <input
                                    type="text"
                                    value={
                                        request.status?.description || ""
                                    }
                                    readOnly
                                />
                            </div>

                            <div className="form-group full-width">
                                <label>Details</label>

                                <textarea
                                    value={request.details}
                                    readOnly
                                    rows="3"
                                />
                            </div>

                        </div>

                        <div className="delete-warning">
                            <strong>Warning:</strong> This action cannot
                            be undone.
                        </div>

                        <div className="delete-buttons">

                            <button
                                type="button"
                                className="delete-button"
                                onClick={handleDelete}
                            >
                                Delete Request
                            </button>

                            <button
                                type="button"
                                className="secondary-button"
                                onClick={() => navigate("/user")}
                            >
                                Cancel
                            </button>

                        </div>

                    </div>

                ) : null}

            </div>

        </main>

        <footer className="app-footer">
            Copyright © 2025 Accenture. All rights reserved.
        </footer>

    </div>
);
}

export default DeleteRequest;