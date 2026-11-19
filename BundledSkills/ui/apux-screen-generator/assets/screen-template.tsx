import "@abb-hmi/apux";
import "@abb-hmi/apux/apux.css";

// Project-owned declaration file (e.g. src/apux.d.ts):
/// <reference types="@abb-hmi/apux-jsx" />

// Example PCP industrial screen template demonstrating ABB UX principles:
// 1. One primary action per view (Save / Apply Setpoints).
// 2. Greys carry the canvas structure; red is reserved for meaning and primary focus.
// 3. Plant hierarchy breadcrumbs for industrial orientation.
// 4. Grouped cards on calm page canvas (--apux-background-default).
// 5. Plain-language labels ("Motor Current", not "ICR_01A") with right-aligned tabular numbers.
// 6. Semantic status indicators with text and icons, never color alone.

export function ProcessUnitScreen() {
  return (
    <div
      style={{
        backgroundColor: "var(--apux-background-default)",
        minHeight: "100vh",
        padding: "1.5rem",
        display: "grid",
        gap: "1.5rem",
        fontFamily: '"ABBvoice", sans-serif',
      }}
    >
      {/* 1. Plant Hierarchy Navigation */}
      <apux-breadcrumbs>
        <apux-breadcrumb href="/plants">Plant Operations</apux-breadcrumb>
        <apux-breadcrumb href="/plants/area-04">Area 04 - Chemical Processing</apux-breadcrumb>
        <apux-breadcrumb>Feed Pump FP-101</apux-breadcrumb>
      </apux-breadcrumbs>

      {/* 2. Header: Equipment Title, Live Status, and View-Level Controls */}
      <div
        style={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          flexWrap: "wrap",
          gap: "1rem",
        }}
      >
        <div>
          <h1 style={{ margin: 0, fontSize: "1.75rem", fontWeight: 700, color: "var(--apux-foreground-primary)" }}>
            Feed Pump FP-101
          </h1>
          <span style={{ fontSize: "0.875rem", fontWeight: 300, color: "var(--apux-foreground-secondary)" }}>
            Primary slurry feed pump • Process Loop PL-402
          </span>
        </div>
        <div style={{ display: "flex", alignItems: "center", gap: "1rem" }}>
          <apux-status status="success">Running - Normal</apux-status>
          <apux-button variant="ghost" icon="refresh" type="button">
            Refresh Telemetry
          </apux-button>
        </div>
      </div>

      {/* 3. Operational Grid: Process Variables & Control Parameters */}
      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(auto-fit, minmax(320px, 1fr))",
          gap: "1.5rem",
        }}
      >
        {/* Card A: Live Process Telemetry (Aligned Tabular Measurements) */}
        <apux-card>
          <h2 style={{ margin: "0 0 1rem 0", fontSize: "1.25rem", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
            Live Telemetry
          </h2>
          <div style={{ display: "grid", gap: "0.75rem" }}>
            <div style={{ display: "flex", justifyContent: "space-between", borderBottom: "1px solid var(--apux-border-default)", paddingBottom: "0.5rem" }}>
              <span style={{ fontWeight: 400, color: "var(--apux-foreground-primary)" }}>Motor Current</span>
              <span style={{ fontVariantNumeric: "tabular-nums", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
                48.2 <span style={{ fontWeight: 400, color: "var(--apux-foreground-secondary)" }}>A</span>
              </span>
            </div>
            <div style={{ display: "flex", justifyContent: "space-between", borderBottom: "1px solid var(--apux-border-default)", paddingBottom: "0.5rem" }}>
              <span style={{ fontWeight: 400, color: "var(--apux-foreground-primary)" }}>Bearing Temperature</span>
              <span style={{ fontVariantNumeric: "tabular-nums", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
                64.5 <span style={{ fontWeight: 400, color: "var(--apux-foreground-secondary)" }}>°C</span>
              </span>
            </div>
            <div style={{ display: "flex", justifyContent: "space-between", borderBottom: "1px solid var(--apux-border-default)", paddingBottom: "0.5rem" }}>
              <span style={{ fontWeight: 400, color: "var(--apux-foreground-primary)" }}>Discharge Pressure</span>
              <span style={{ fontVariantNumeric: "tabular-nums", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
                12.4 <span style={{ fontWeight: 400, color: "var(--apux-foreground-secondary)" }}>bar</span>
              </span>
            </div>
            <div style={{ display: "flex", justifyContent: "space-between" }}>
              <span style={{ fontWeight: 400, color: "var(--apux-foreground-primary)" }}>Flow Rate</span>
              <span style={{ fontVariantNumeric: "tabular-nums", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
                185.0 <span style={{ fontWeight: 400, color: "var(--apux-foreground-secondary)" }}>m³/h</span>
              </span>
            </div>
          </div>
        </apux-card>

        {/* Card B: Control Setpoints & Operating Mode */}
        <apux-card>
          <h2 style={{ margin: "0 0 1rem 0", fontSize: "1.25rem", fontWeight: 500, color: "var(--apux-foreground-primary)" }}>
            Setpoint Configuration
          </h2>
          <form
            onSubmit={(e) => {
              e.preventDefault();
            }}
            style={{ display: "grid", gap: "1rem" }}
          >
            <apux-field label="Target Flow Rate" description="Operating range: 50.0 - 220.0 m³/h">
              <apux-input type="number" name="targetFlow" value="185.0" required block />
            </apux-field>

            <apux-field label="Discharge Pressure Cutoff" description="Emergency trip threshold">
              <apux-input type="number" name="pressureCutoff" value="16.0" required block />
            </apux-field>

            <apux-field label="Automatic Speed Modulation">
              <apux-switch name="autoModulation" checked>
                Enable closed-loop PID control
              </apux-switch>
            </apux-field>

            {/* 4. Action Toolbar: Exactly ONE primary button */}
            <apux-toolbar>
              <apux-button variant="primary" type="submit" icon="check-mark">
                Apply Setpoints
              </apux-button>
              <apux-button variant="ghost" type="button" icon="refresh">
                Revert to Defaults
              </apux-button>
            </apux-toolbar>
          </form>
        </apux-card>
      </div>
    </div>
  );
}

