mport { MapContainer, TileLayer, Circle, CircleMarker, Popup, useMapEvents } from 'react-leaflet';

const KOSOVO_CENTER = [42.6, 20.9];

function ClickCatcher({ onPick }) {
  useMapEvents({ click: (e) => onPick && onPick(e.latlng.lat, e.latlng.lng) });
  return null;
}

/**
 * Hartë e thjeshtë. Përdor CircleMarker/Circle (jo ikonat e Leaflet) që të mos ketë probleme me asete në Vite.
 * markers: [{lat, lng, label, color}], areas: [{lat, lng, radius, label, color}]
 */
export default function MapView({ center, zoom = 9, markers = [], areas = [], onPick }) {
  return (
    <MapContainer center={center || KOSOVO_CENTER} zoom={zoom} className="map" scrollWheelZoom>
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
        url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
      />
      {onPick && <ClickCatcher onPick={onPick} />}
      {areas.map((a, i) => (
        <Circle
          key={`a${i}`}
          center={[a.lat, a.lng]}
          radius={a.radius}
          pathOptions={{ color: a.color || '#1971c2', fillOpacity: 0.15 }}
        >
          {a.label && <Popup>{a.label}</Popup>}
        </Circle>
      ))}
      {markers.map((m, i) => (
        <CircleMarker
          key={`m${i}`}
          center={[m.lat, m.lng]}
          radius={8}
          pathOptions={{ color: m.color || '#e8590c', fillOpacity: 0.9 }}
        >
          {m.label && <Popup>{m.label}</Popup>}
        </CircleMarker>
      ))}
    </MapContainer>
  );
}
}
