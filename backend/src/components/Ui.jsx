import { useCallback, useEffect, useState } from "react";
import { S, label } from "../strings.js";

export function Badge({ value, map }) {
  return (
    <span className={`badge ${value}`}>{map ? label(map, value) : value}</span>
  );
}

export function Notice({ kind = "info", children }) {
  if (!children) return null;
  return <div className={`notice ${kind}`}>{children}</div>;
}

/** Ngarkon të dhëna nga API-ja dhe jep gjendjen e ngarkimit/gabimit. */
export function useLoad(loader, deps = []) {
  const [data, setData] = useState(null);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  // eslint-disable-next-line react-hooks/exhaustive-deps
  const run = useCallback(loader, deps);

  const reload = useCallback(async () => {
    setLoading(true);
    setError("");
    try {
      setData(await run());
    } catch (e) {
      setError(e.message);
    } finally {
      setLoading(false);
    }
  }, [run]);

  useEffect(() => {
    reload();
  }, [reload]);

  return { data, error, loading, reload, setData };
}

/** Ekzekuton një veprim me mesazh gabimi/suksesi të përbashkët. */
export function useAction() {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [success, setSuccess] = useState("");

  const run = async (fn, okMessage) => {
    setBusy(true);
    setError("");
    setSuccess("");
    try {
      const result = await fn();
      if (okMessage) setSuccess(okMessage);
      return result;
    } catch (e) {
      setError(e.message);
      return undefined;
    } finally {
      setBusy(false);
    }
  };

  return { busy, error, success, run, setError, setSuccess };
}

export function SkillCheckboxes({ skills, selected, onChange }) {
  const toggle = (id) => {
    onChange(
      selected.includes(id)
        ? selected.filter((x) => x !== id)
        : [...selected, id],
    );
  };
  return (
    <div className="checks">
      {skills.map((s) => (
        <label key={s.id}>
          <input
            type="checkbox"
            checked={selected.includes(s.id)}
            onChange={() => toggle(s.id)}
          />
          {s.name}
          {s.requiresCertification ? " (certifikatë)" : ""}
        </label>
      ))}
    </div>
  );
}
