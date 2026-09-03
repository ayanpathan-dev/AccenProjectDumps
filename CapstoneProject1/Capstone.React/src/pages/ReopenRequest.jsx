import { useEffect, useState } from "react";
import { useNavigate, useParams } from "react-router-dom";
import api from "../services/api";

function ReopenRequest() {
    const { id } = useParams();
    const navigate = useNavigate();

    const [request, setRequest] = useState(null);
    const [justification, setJustification] = useState("");
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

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

    const handleReopen = async (e) => {
        e.preventDefault();

        setError("");
        setMessage("");

        if (!justification.trim()) {
            setError("Justification is mandatory.");
            return;
        }

        try {
            const reopenRequest = {
                requestId: request.requestId,
                description: request.description,
                details: request.details,
                raisedBy: request.raisedBy,
                raisedOn: request.raisedOn,
                justification: justification,
                reqStatus: 2
            };

            const response = await api.post(
                "/ITSRPAPI/reopen",
                reopenRequest
            );

            console.log(
                "Reopened request:",
                response.data
            );

            setMessage(
                "Service request reopened successfully."
            );

        } catch (err) {
            console.error(
                "Error reopening request:",
                err
            );

            if (typeof err.response?.data === "string") {
                setError(err.response.data);
            } else if (err.response?.data?.title) {
                setError(err.response.data.title);
            } else {
                setError(
                    "Unable to reopen service request."
                );
            }
        }
    };

    if (loading) {
        return <p>Loading...</p>;
    }

    return (
    <div className="reopen-page">

        <header className="app-header">
            <h1>IT Service Portal</h1>
            <p>Re-Open Service Request</p>
        </header>

        <main className="reopen-container">

            <div className="reopen-card">

                <div className="reopen-title">

                    <div>
                        <h2>Re-Open Service Request</h2>
                        <p>
                            Review the request and provide a justification
                            to re-open it.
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

                    <div className="reopen-success">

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

                    <form onSubmit={handleReopen}>

                        <div className="reopen-form">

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

                            <div className="form-group full-width">
                                <label>Details</label>

                                <textarea
                                    value={request.details}
                                    readOnly
                                    rows="3"
                                />
                            </div>

                            <div className="form-group full-width">
                                <label>Justification *</label>

                                <textarea
                                    value={justification}
                                    onChange={(e) =>
                                        setJustification(
                                            e.target.value
                                        )
                                    }
                                    placeholder="Enter reason for re-opening this request"
                                    rows="3"
                                />
                            </div>

                        </div>

                        <div className="reopen-buttons">

                            <button
                                type="submit"
                                className="primary-button"
                            >
                                Re-Open Request
                            </button>

                            <button
                                type="button"
                                className="secondary-button"
                                onClick={() => navigate("/user")}
                            >
                                Cancel
                            </button>

                        </div>

                    </form>

                ) : null}

            </div>

        </main>

        <footer className="app-footer">
            Copyright © 2025 Accenture. All rights reserved.
        </footer>

    </div>
);
}

export default ReopenRequest;