import { useState } from "react";
import { useNavigate } from "react-router-dom";
import api from "../services/api";

function Login() {
    const [userName, setUserName] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState("");

    const navigate = useNavigate();

    const handleLogin = async (e) => {
        e.preventDefault();

        setError("");

        if (!userName.trim() || !password.trim()) {
            setError("Please enter username and password.");
            return;
        }

        try {
            const response = await api.get(
                "/ITSRPAPI/Authenticate",
                {
                    params: {
                        userName: userName,
                        password: password,
                    },
                }
            );

            const data = response.data;

            // Save JWT token separately
            localStorage.setItem(
                "token",
                data.token
            );

            // Save only required user information
            const user = {
                userName: data.userName,
                roleId: data.roleId,
                role: data.role
            };

            localStorage.setItem(
                "user",
                JSON.stringify(user)
            );

            // RoleId 1 = User
            // RoleId 2 = Admin
            if (data.roleId === 2) {
                navigate("/admin");
            } else if (data.roleId === 1) {
                navigate("/user");
            } else {
                setError("Invalid user role.");
            }

        } catch (error) {

            console.error(
                "Login error:",
                error
            );

            if (
                error.response &&
                (
                    error.response.status === 401 ||
                    error.response.status === 404
                )
            ) {
                setError(
                    "Invalid username or password."
                );
            } else {
                setError(
                    "Unable to connect to the server."
                );
            }
        }
    };

    return (
        <div className="login-page">

            <div className="login-container">

                <h1>USER LOGIN</h1>

                <form onSubmit={handleLogin}>

                    <div className="form-group">

                        <label>
                            Username
                        </label>

                        <input
                            type="text"
                            value={userName}
                            onChange={(e) =>
                                setUserName(e.target.value)
                            }
                            placeholder="Enter username"
                        />

                    </div>

                    <div className="form-group">

                        <label>
                            Password
                        </label>

                        <input
                            type="password"
                            value={password}
                            onChange={(e) =>
                                setPassword(e.target.value)
                            }
                            placeholder="Enter password"
                        />

                    </div>

                    {error && (
                        <p className="error-message">
                            {error}
                        </p>
                    )}

                    <button type="submit">
                        LOGIN
                    </button>

                </form>

            </div>

        </div>
    );
}

export default Login;