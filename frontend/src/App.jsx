import Heading from "./components/Heading";
import BowlerTable from "./components/BowlerTable";
import "./App.css";

function App() {
  return (
    <div className="app">
      <Heading />
      <main>
        <BowlerTable />
      </main>
    </div>
  );
}

export default App;
