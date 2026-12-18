<div align="center">

<img src="app_icon.svg" alt="Framex Logo" width="84" height="84" />

# Framex

**Otimizador de FPS, Windows, Telemetria em Tempo Real & Hardware — Neon Grid Edition**

![Versão](https://img.shields.io/badge/versão-2.0.0-00E599?style=for-the-badge&labelColor=000F0C)
![Plataforma](https://img.shields.io/badge/Windows-10%20%2F%2011%20(64--bit)-132C26?style=for-the-badge&labelColor=000F0C)
![Compatibilidade](https://img.shields.io/badge/Hardware-AMD%20%7C%20Intel%20%7C%20NVIDIA-132C26?style=for-the-badge&labelColor=000F0C)
![Tecnologia](https://img.shields.io/badge/C%23%20%2F%20WPF-.NET%20Framework%204.x-132C26?style=for-the-badge&labelColor=000F0C)

[**Baixar Instalador (Releases)**](https://github.com/jhonxtan/PC-Booster-Pro/releases/latest) • [**Funcionalidades**](#-funcionalidades) • [**Como Compilar**](#-como-instalar) • [**Changelog**](CHANGELOG.md)

</div>

---

## Sobre o Projeto

O **Framex** é um aplicativo nativo para Windows (C# / WPF) sem dependências externas, projetado com estética **Dark-first Minimalism + Neon Grid (`#000F0C` / `#00E599`)** e ícones **Lucide** para extrair o máximo de desempenho, reduzir latência (*input lag*), monitorar hardware em tempo real e otimizar jogos competitivos de FPS.

| Cor | Hex | Papel na Interface |
| --- | --- | --- |
| **Obsidiana Esmeralda** | `#000F0C` | Canvas principal, base minimalista e contraste |
| **Neon Mint** | `#00E599` | Ações primárias, gráficos ativos, badges, toggles e sinais |
| **Grade Arquitetônica** | `#132C26` | Divisórias `1px` e malha modular de fundo |
| **Off-White Técnico** | `#EEF6F3` | Tipografia primária e valores tabulares (`Consolas`) |

---

## Funcionalidades

### 1. Visão Geral (Dashboard) + Mini HUD Flutuante
- **Telemetria em Tempo Real** detalhada com nome do hardware, porcentagem e uso real:
  - **CPU & GPU:** mini gráfico de linha temporal em tempo real.
  - **Memória RAM & Disco C::** barras de progresso com GB usado / total / livre.
- **Mini HUD Flutuante (`HUD`):** barra compacta *Always-on-Top* arrastável para qualquer monitor exibindo CPU %, GPU %, Temperaturas, RAM, Rede e botão rápido de Super Boost.
- **Bandeja do Sistema (System Tray) & Auto-Boost:** minimiza para a bandeja e detecta automaticamente jogos competitivos (`CS2`, `VALORANT`, `Fortnite`, `Apex`, `COD`, `R6`, `Overwatch`, etc.), elevando prioridade e aplicando boost ao abrir o jogo.

### 2. Otimizador de Windows
- Leitura real de status e reversão de 1 clique para Modo de Jogo, Xbox Game DVR Off, Apps UWP em segundo plano, Transparência/Menus (`10ms`), Telemetria, Precisão 1:1 de Mouse, Rede/DNS `[Admin]`, Agendador **MMCSS** `[Admin]` e Fix **MPO** `[Admin]`.

### 3. Jogos — Otimizador, FPS Pro Presets & CS2 Pro Config
- **Otimizador & Biblioteca:** Motor Turbo Gamer + detecção automática de jogos instalados para forçar GPU de Alto Desempenho (`GpuPreference=2`).
- **FPS Pro Presets:** perfis dedicados com ações reais em 1 clique (**GPU Alta + FSO Off + Limpeza de Shaders + Checklist adaptado à GPU**) para **VALORANT**, **Call of Duty / Warzone**, **Rainbow Six Siege**, **Fortnite**, **Apex Legends** e **Overwatch 2**.
- **CS2 Pro Config:** 3 perfis prontos de `autoexec.cfg` com backup automático e Launch Options calculadas para os núcleos da sua CPU.

### 4. Limpeza Profunda
- **Temporários**, **Caches** (DirectX, AMD, NVIDIA, navegadores, Discord, Steam, Epic) e **Restos de Apps Removidos** (pastas órfãs, registro e atalhos quebrados).

### 5. Meu Hardware
- Controles nativos via **Win32 `powrprof.dll`** e Registro: **Core Parking Off**, **PCIe ASPM Off**, **MPO Off**, **HAGS**, **SSD ReTrim**, seletor de Planos de Energia e alerta inteligente de **Hz do Monitor**.

### 6. Processos & Boot
- Busca de processos em tempo real, finalização rápida de apps não-essenciais e gerenciador de inicialização do Windows.

### 7. Monitor de Hardware, Temperaturas & DNS Benchmark
- Sensores em tempo real de **CPU, Memória RAM, GPU (3D % + VRAM), Disco I/O (MB/s), Rede (↓ / ↑)** e **Temperaturas (°C)** com alertas térmicos configuráveis.
- **Benchmark de DNS & Latência Gamer:** mede Ping médio, Jitter e perda de pacotes (Cloudflare, Google, Quad9, OpenDNS e Valve/Steam BR) com aplicação de DNS em 1 clique.
- **Exportar Diagnóstico:** salva relatório completo do sistema em `.txt` / `.md`.

### 8. Ajustes & Atualizações
- Preferências persistentes (`config.ini`), controle de System Tray, Auto-Boost, limite de alerta térmico e **Verificação de Atualizações** integrada ao GitHub Releases.

---

## Como Instalar

### Opção 1 — Instalador Oficial
1. Baixe **`Framex_Setup.exe`** na aba [**Releases**](https://github.com/jhonxtan/PC-Booster-Pro/releases/latest).
2. Execute o instalador para criar atalhos e registrar no **Painel de Controle** (com desinstalador nativo `Uninstall.exe`).

### Opção 2 — Compilar direto do código-fonte
Não requer Visual Studio — usa o compilador `csc.exe` nativo do Windows 10/11:

```bat
git clone https://github.com/jhonxtan/PC-Booster-Pro.git
cd PC-Booster-Pro
build.bat
```

O script gera `Framex.exe` e `Framex_Setup.exe` diretamente na pasta do projeto.

---

## Estrutura do Projeto

```text
├── GameBoosterPro.cs   # Shell Neon Grid, Dashboard, Tray, Auto-Boost e Mini HUD
├── ViewsExtra.cs       # Telas (Windows, Jogos/FPS/CS2, Limpeza, Hardware, Processos, Monitor, Ajustes)
├── SystemEngine.cs     # Engine Win32/WMI (hardware, temperaturas, DNS, FPS presets, limpeza, updates)
├── Setup.cs            # Instalador e desinstalador gráfico standalone (Framex_Setup.exe)
├── build.bat           # Script único de compilação
├── app.ico             # Ícone multi-resolução Neon Grid
├── app_icon.svg        # Ícone vetorial oficial
├── CHANGELOG.md        # Histórico de versões
└── LICENSE             # Licença MIT
```
