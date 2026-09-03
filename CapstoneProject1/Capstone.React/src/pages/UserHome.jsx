import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function UserHome() {
    const navigate = useNavigate();

    const [requests, setRequests] = useState([]);
    const [loading, setLoading] = useState(true);

    const user = JSON.parse(localStorage.getItem("user"));

    useEffect(() => {
        loadRequests();
    }, []);

    const loadRequests = async () => {
        try {
            const response = await api.get(
                "/ITSRPAPI/GetRequestByuserName",
                {
                    params: {
                        userName: user.userName
                    }
                }
            );

            console.log("User requests:", response.data);

            setRequests(response.data);
        } catch (error) {
            console.error("Error loading requests:", error);
        } finally {
            setLoading(false);
        }
    };

    const logout = () => {
        localStorage.removeItem("user");
    localStorage.removeItem("token");

    navigate("/");

    };

    return (
        <>
            <header className="app-header">
                <h1>
                    Your One Stop Web Site For All Service Requests!
                </h1>
            </header>

            <div className="home-container">

                <div className="top-section">
                    <h2>Welcome {user?.userName}</h2>

                    <button onClick={logout}>
                        Logout
                    </button>
                </div>

                <button onClick={() => navigate("/user/create")}>
                    Raise New Request
                </button>

                <h3>My Service Requests</h3>

                {loading ? (
                    <p>Loading...</p>
                ) : requests.length === 0 ? (
                    <p>No service requests found.</p>
                ) : (
                    <table className="request-table">
                        <thead>
                            <tr>
                                <th>Request ID</th>
                                <th>Description</th>
                                <th>Requested By</th>
                                <th>Creation Date</th>
                                <th>Request Status</th>
                                <th>Action</th>
                            </tr>
                        </thead>

                        <tbody>
    {requests.map((request) => {

        
        return (
            <tr key={request.requestId}>

                <td>{request.requestId}</td>

                <td>{request.description}</td>

                <td>{request.raisedBy}</td>

                <td>
                    {new Date(
                        request.raisedOn
                    ).toLocaleString()}
                </td>

                <td>
                    {request.status?.description}
                </td>

                <td>

                    {request.status?.description === "New" && (
                        <button
                            onClick={() =>
                                navigate(
                                    `/user/delete/${request.requestId}`
                                )
                            }
                        >
                            Delete
                        </button>
                    )}

                    {request.status?.description === "Closed" && (
                        <button
                            onClick={() =>
                                navigate(
                                    `/user/reopen/${request.requestId}`
                                )
                            }
                        >
                            Re-Open
                        </button>
                    )}

                </td>

            </tr>
        );
    })}
</tbody>
                    </table>
                )}

            </div>
        </>
    );
}

export default UserHome;