# SceneSwitcher - Navegação de Cenas

## Como usar

1. Arraste o `SceneSwitcher.cs` em qualquer GameObject da cena onde quiser habilitar a navegação (geralmente em um GameObject vazio "SceneSwitcher" ou no GameManager).

2. Pressione Play e use os teclados numéricos:
   - **1** (Alpha ou Keypad) → Fase 1
   - **2** (Alpha ou Keypad) → Boss Fase 1
   - **3** (Alpha ou Keypad) → Fase 2
   - **4** (Alpha ou Keypad) → Boss Fase 2
   - **5** (Alpha ou Keypad) → Fase 3
   - **6** (Alpha ou Keypad) → Cena Boss 3
   - **7** (Alpha ou Keypad) → Final

## Funcionalidades

- Funciona com **ambos** os teclados: teclado superior (Alpha1-7) e keypad numérico lateral
- Limpa o checkpoint automaticamente ao mudar de cena
- Log detalhado no console para debug

## Cenas suportadas

As cenas devem estar nas Build Settings do Unity:
- `Fase1`
- `BossFase1`
- `Fase2`
- `BossFase2`
- `Fase03`
- `CenaBoss3`
- `FinalCena`

## Editor

O `SceneSwitcherEditor.cs` (na pasta Assets/Editor) adiciona um botão "Verificar Build Settings" no inspector para checar se todas as cenas estão configuradas.