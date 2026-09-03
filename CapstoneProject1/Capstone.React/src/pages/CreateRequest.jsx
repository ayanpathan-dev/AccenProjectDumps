import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function CreateRequest() {
    const navigate = useNavigate();

    const user = JSON.parse(localStorage.getItem("user"));

    const [description, setDescription] = useState("");
    const [details, setDetails] = useState("");
    const [justification, setJustification] = useState(
        "Required for office work"
    );

    const [message, setMessage] = useState("");
    const [error, setError] = useState("");

    const handleSubmit = async (e) => {
        e.preventDefault();

        setError("");
        setMessage("");

        if (!description.trim() || !details.trim()) {
            setError("Description and Details are required.");
            return;
        }

        try {
            const request = {
                description: description,
                details: details,
                raisedBy: user.userName,
                raisedOn: new Date().toISOString(),
                justification: justification,
                reqStatus: 1,
            };

            const response = await api.post(
                "/ITSRPAPI/CreateNewSerRequest",
                request
            );

            setMessage(
                `Request Added Successfully. Your request Id is ${response.data.requestId}`
            );

            setDescription("");
            setDetails("");

        } catch (err) {
            console.error("Error creating request:", err);

            if (err.response?.data?.errors) {
                const errors = err.response.data.errors;

                const errorMessages = Object.entries(errors)
                    .flatMap(([field, messages]) =>
                        messages.map((msg) => `${field}: ${msg}`)
                    )
                    .join(" ");

                setError(errorMessages);
            }
            else if (typeof err.response?.data === "string") {
                setError(err.response.data);
            }
            else if (err.response?.data?.title) {
                setError(err.response.data.title);
            }
            else {
                setError("Unable to create service request.");
            }
        }
    };

    return (
        <div className="request-page">

            <header className="app-header">
                <h1>IT Service Portal</h1>
                <p>Your One Stop Website For All Service Requests</p>
            </header>

            <main className="request-container">

                <div className="request-heading">
                    <h2>Welcome, {user?.userName}</h2>
                    <p>Create a new service request</p>
                </div>

                <form onSubmit={handleSubmit}>

                    <div className="form-group">
                        <label>Description</label>

                        <input
                            type="text"
                            value={description}
                            onChange={(e) =>
                                setDescription(e.target.value)
                            }
                            placeholder="Enter request description"
                        />
                    </div>

                    <div className="form-group">
                        <label>Details</label>

                        <textarea
                            value={details}
                            onChange={(e) =>
                                setDetails(e.target.value)
                            }
                            placeholder="Enter details about your request"
                            rows="5"
                        />
                    </div>

                    <div className="form-group">
                        <label>Justification</label>

                        <input
                            type="text"
                            value={justification}
                            onChange={(e) =>
                                setJustification(e.target.value)
                            }
                        />
                    </div>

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

                    <button
                        type="submit"
                        className="primary-button"
                    >
                        Submit Request
                    </button>

                </form>

                <button
                    className="secondary-button"
                    onClick={() => navigate("/user")}
                >
                    ← Back to Requests
                </button>

            </main>

            <footer className="app-footer">
                Copyright © 2025 Accenture. All rights reserved.
            </footer>

        </div>
    );
}

export default CreateRequest;