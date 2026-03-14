import { useState, useEffect } from "react";

// Call API directly (backend must be running on port 5106). Proxy /api also works if both run together.
const API_BASE =
  import.meta.env.DEV && typeof window !== "undefined"
    ? "http://localhost:5106/api"
    : "/api";

function BowlerTable() {
  const [bowlers, setBowlers] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    fetch(`${API_BASE}/bowlers`)
      .then((res) => {
        if (!res.ok) throw new Error("Failed to load bowlers");
        return res.json();
      })
      .then((data) => {
        setBowlers(data);
        setError(null);
      })
      .catch((err) => {
        const message =
          err.message === "Failed to fetch" || err.name === "TypeError"
            ? "Could not reach the API. Start the backend with: cd backend/WebApplication2/WebApplication2 && dotnet run"
            : err.message;
        setError(message);
      })
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <p>Loading bowlers…</p>;
  if (error) return <p className="error">Error: {error}</p>;

  return (
    <div className="table-wrapper">
      <table>
        <thead>
          <tr>
            <th>Bowler Name</th>
            <th>Team Name</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {bowlers.map((b, i) => (
            <tr key={i}>
              <td>{b.bowlerName}</td>
              <td>{b.teamName}</td>
              <td>{b.address}</td>
              <td>{b.city}</td>
              <td>{b.state}</td>
              <td>{b.zip}</td>
              <td>{b.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default BowlerTable;
