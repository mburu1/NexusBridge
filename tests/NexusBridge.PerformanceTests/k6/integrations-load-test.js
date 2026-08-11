// Placeholder k6 load-test script. Run with: k6 run integrations-load-test.js
import http from 'k6/http';

export const options = {
  vus: 10,
  duration: '30s',
};

export default function () {
  http.get('https://localhost:5001/api/integrations');
}
