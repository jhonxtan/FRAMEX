# Changelog

Todas as mudanças relevantes do **Framex** são documentadas neste arquivo.

## [2.1.0] - 2026-12-18

### Adicionado
- **Stutter Watchdog (Detector de "Ladrões de 1% Low"):** monitora automaticamente processos fora do jogo que causam picos de CPU/RAM durante partidas, gera relatório pós-partida e permite **Silenciar em Jogos** ou **Encerrar** com 1 clique na aba **07 | Monitor**.
- **Isolamento Automático de Núcleos via Win32 `GetSystemCpuSetInformation`:** detecta a topologia real de qualquer CPU Intel ou AMD (Híbrida P-Cores/E-Cores, AMD Multi-CCD/X3D ou Homogênea) sem listas manuais, isolando processos de fundo nos núcleos secundários durante partidas e restaurando ao fechar.
- **Hotkeys Globais (`RegisterHotKey`):** `Ctrl + Shift + H` (Mostrar/Ocultar Mini HUD) e `Ctrl + Shift + B` (Super Boost instantâneo) funcionando de qualquer jogo/janela.
- **Rede Gamer Avançada (Nagle Off / `TCPNoDelay`) + Ping ao Vivo (`ms`) no Mini HUD:** toggle 3 estados para `TcpAckFrequency=1`/`TCPNoDelay=1` e latência em tempo real exibida direto no widget flutuante.
- **Otimizações para PC Fraco + Switch de 3 estados (`OFF` / `PADRÃO` / `OTIMIZADO`):** preset 1-clique **Modo PC Fraco** e 6 ajustes leves (Animações/Sombras Off, Widgets/Edge Boost Off, SysMain Off, Windows Search Off, `Win32PrioritySeparation=0x26` e Hibernação Off).

### Corrigido
- Adicionado manifesto Win32 (`app.manifest`) para Windows 10/11 eliminando o alerta falso do Auxiliar de Compatibilidade após a desinstalação.
- Corrigida entrada duplicada no Painel de Controle (`HKCU` exclusivo com `SHChangeNotify`).

## [2.0.0] - 2026-12-18

### Adicionado
- **Rebrand para Framex — Neon Grid Edition:** redesign completo para **Dark-first Minimalism + Neon Grid** (`#000F0C` / `#00E599`), malha arquitetônica vetorial de fundo, tipografia tabular (`Consolas`) e ícones **Lucide** em todos os componentes.
- **Telemetria em Tempo Real Avançada:** cards de CPU e GPU com mini gráficos de linha temporal ao vivo, cards de RAM e Disco com barras de progresso e detalhamento completo de modelo, porcentagem e GB em uso.
- **Mini HUD Flutuante (`Always-on-Top`):** widget Neon arrastável exibindo CPU %, GPU %, Temperaturas, RAM, Rede e botão rápido de Super Boost.
- **Monitor de Hardware & Temperaturas (`07 | Monitor`):** sensores ao vivo de CPU, RAM, GPU 3D/VRAM, Disco I/O (MB/s), Rede (Download/Upload), volumes de armazenamento e temperaturas (`°C`) com alertas térmicos configuráveis.
- **Benchmark de DNS & Latência Gamer:** teste de Ping, Jitter e perda de pacotes (Cloudflare, Google, Quad9, OpenDNS e Steam BR) com aplicação de DNS em 1 clique.
- **FPS Pro Presets (dentro de `03 | Jogos`):** presets dedicados para **VALORANT**, **Call of Duty / Warzone**, **Rainbow Six Siege**, **Fortnite**, **Apex Legends** e **Overwatch 2** (GPU Alto Desempenho, FSO Off, limpeza de shaders e checklist competitivo), além de **CS2 Pro Config** integrado em sub-aba.
- **System Tray & Auto-Boost Automático:** minimização para a bandeja do Windows e detecção automática de jogos competitivos para boost em segundo plano.
- **Exportar Diagnóstico & Verificar Atualizações:** geração de relatório técnico em `.txt`/`.md` e verificação de novas releases no GitHub (TLS 1.2).
- **Novo `app.ico` multi-resolução e `build.bat` único:** limpeza de scripts legados e instalador `Framex_Setup.exe` com fallback automático contra bloqueios de arquivo do Windows.
- **Instalador e Desinstalador Nativos (`Setup.cs`):** gera `PCBoosterPro_Setup.exe` (instalador standalone de arquivo único com recursos embutidos) e `Uninstall.exe`, com registro oficial em **Painel de Controle → Programas e Recursos** e **Configurações → Aplicativos**.
- **Suporte 100% Universal (AMD, Intel & NVIDIA):**
  - Detecção automática de CPU (incluindo identificação de CPUs Intel Híbridas 12ª–14ª gen), GPU, VRAM, RAM, volumes e taxa máxima real do monitor via Win32 `EnumDisplaySettings`.
  - Guias de CS2 adaptados automaticamente para **NVIDIA (Reflex + Painel NVIDIA)** ou **AMD Radeon (Anti-Lag + Adrenalin)** e cálculo dinâmico de `-threads`.
  - Limpeza de caches de shaders expandida para **DirectX**, **AMD (`DxCache/GLCache/VkCache`)** e **NVIDIA (`DXCache/GLCache/NV_Cache`)**.
- **Otimizador de Windows:** leitura real de status e toggle reversível para Game Mode, Game DVR, Apps UWP, Transparência/Menus, Telemetria, Mouse 1:1, Rede/DNS, MMCSS e MPO.
- **Limpeza Profunda:** arquivos temporários, caches de GPU/navegadores/launchers e scanner inteligente de restos de apps já desinstalados (pastas órfãs, entradas de registro quebradas e atalhos `.lnk` inválidos).
- **Controles Dedicados de Hardware Interativos:** switches com leitura e escrita instantânea via API nativa **Win32 `powrprof.dll`** (Core Parking Off, PCIe ASPM Off, Fix MPO, HAGS e SSD ReTrim).
- **Gerenciador de Processos & Inicialização:** busca em tempo real, encerramento de não-essenciais e controle de itens de boot (`HKCU`, `HKLM` e pasta Inicializar).
- **Preferências Persistentes (`config.ini`):** inicialização com o Windows e personalização do Super Boost.

### Corrigido
- Corrigido arrasto da janela borderless (`WindowStyle.None`) com suporte a duplo-clique para maximizar sem cobrir a barra de tarefas e restauração proporcional ao arrastar maximizado.
- Removidos dados simulados de disco/processos e substituídos por medições reais do sistema.
- Corrigida leitura de configurações de energia no Windows em português substituindo o parser textual do `powercfg` por chamadas diretas à `powrprof.dll`.
