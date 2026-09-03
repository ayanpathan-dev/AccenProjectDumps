import { BrowserRouter, Routes, Route, Navigate } from "react-router-dom";

import Login from "./pages/Login";
import UserHome from "./pages/UserHome";
import AdminHome from "./pages/AdminHome";
import CreateRequest from "./pages/CreateRequest";
import DeleteRequest from "./pages/DeleteRequest";
import ReopenRequest from "./pages/ReopenRequest";
import SearchRequest from "./pages/SearchRequest";

function ProtectedRoute({ children, role }) {

    const token = localStorage.getItem("token");
    const storedUser = localStorage.getItem("user");

    // Not logged in
    if (!token || !storedUser) {
        return <Navigate to="/" replace />;
    }

    let user;

    try {
        user = JSON.parse(storedUser);
    } catch {
        localStorage.removeItem("token");
        localStorage.removeItem("user");

        return <Navigate to="/" replace />;
    }

    // Logged in but wrong role
    if (role && Number(user.roleId) !== role) {
        return <Navigate to="/" replace />;
    }

    return children;
}

function App() {
    return (
        <BrowserRouter>
            <Routes>

                {/* Public route */}
                <Route
                    path="/"
                    element={<Login />}
                />

                {/* ================= USER ROUTES ================= */}

                <Route
                    path="/user"
                    element={
                        <ProtectedRoute role={1}>
                            <UserHome />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/user/create"
                    element={
                        <ProtectedRoute role={1}>
                            <CreateRequest />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/user/delete/:id"
                    element={
                        <ProtectedRoute role={1}>
                            <DeleteRequest />
                        </ProtectedRoute>
                    }
                />

                <Route
                    path="/user/reopen/:id"
                    element={
                        <ProtectedRoute role={1}>
                            <ReopenRequest />
                        </ProtectedRoute>
                    }
                />

                {/* ================= ADMIN ROUTES ================= */}

                <Route
                    path="/admin"
                    element={
                        <ProtectedRoute role={2}>
                            <AdminHome />
                        </ProtectedRoute>
                    }
                />
               <Route
    path="/admin/search"
    element={
        <ProtectedRoute role={2}>
            <SearchRequest />
        </ProtectedRoute>
    }
    />
                

                {/* Unknown URL */}
                <Route
                    path="*"
                    element={<Navigate to="/" replace />}
                />

            </Routes>
        </BrowserRouter>
    );
}

export default App;