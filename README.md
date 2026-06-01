# QR Code Direct Flow

![.NET](https://img.shields.io/badge/.NET-10%20Preview%203-blue)
![MAUI](https://img.shields.io/badge/.NET%20MAUI-Windows%20%7C%20Android%20%7C%20iOS-purple)
![Platform](https://img.shields.io/badge/Focus-Windows%20First-brightgreen)
![Privacy](https://img.shields.io/badge/Privacy-100%25%20Local-success)

---

## 📌 Overview

QR Code Direct Flow is a lightweight .NET MAUI application designed to generate QR codes locally and export them directly as PNG files.

The primary goal is simple:

> Generate QR codes without any external service, without redirection, and without data leaving the device.

---

## ⚙️ Key Principles

- No external API
- No cloud service
- No tracking
- No hidden processing
- No subscription or paid backend
- Fully offline QR generation

Everything is processed locally on the device.

---

## ❓Why this project exists

Many QR code generators rely on external providers:

- Data is sent to third-party servers
- Requests may be logged or stored
- Some features are locked behind paywalls
- Redirections may be injected into generated QR codes

This project removes all of that.

Here:

> The QR code is generated locally and exported directly as a PNG file. Point.

---

## ✨ Features

- Local QR code generation
- Export as PNG file
- Simple file naming (timestamp-based)
- No dependency on online services
- Works primarily on Windows (MAUI desktop focus)
- Cross-platform compatible (Windows / Android / iOS via MAUI)

---

## 📤 Output

The output is a standard PNG file containing the QR code image.

No metadata, no hidden payload, no external dependency.

---

## 🎯 Target Platform

While .NET MAUI allows multi-platform deployment, this project is primarily designed for:

- Windows (primary target)
- Desktop usage scenarios
- Offline environments

Mobile platforms are supported but secondary.

---

## 🧰 Tech Stack

- .NET 10 Preview 3
- .NET MAUI
- QRCoder (QR generation)
- CommunityToolkit.Maui (file saving utilities)

---

## 🧭 Philosophy

This project follows a strict privacy-first approach:

> Your data stays on your device. Always.

No network calls are made.  
No analytics are collected.  
No external rendering services are used.

---

## 🖼️ Output Example

A simple workflow:

1. Enter text or URL
2. Generate QR code locally
3. Export PNG file
4. Done

---

## 🛣️ Roadmap

This project is intentionally minimal, but a few enhancements are planned to improve flexibility and output quality.

### QR Code customization

- [ ] Configure `pixelsPerModule` (QR density / resolution control)
  - Allow users to adjust QR sharpness vs file size
  - Useful for print vs screen usage

- [ ] Error correction level selection
  - Low / Medium / Quartile / High (QRCoder ECC levels)



### Branding / Logo support

- [ ] Embed a centered logo inside the QR code
  - Support PNG/JPEG overlays
  - Scalable logo size relative to QR matrix
  - Optional background padding for better readability

- [ ] Logo-safe error correction adaptation
  - Automatically increase ECC level when logo is enabled

---


## 📄 License

MIT

---

## 🧾 Summary

Fast. Local. Private. No nonsense.

Generate QR codes as PNG files directly on your machine — nothing else happens.