
import { Link } from 'react-router-dom';

export default function NotFound() {
  return (
    <div className="card">
      <h1>Faqja nuk u gjet</h1>
      <p><Link to="/">Kthehu te ballina</Link></p>
    </div>
  );
}