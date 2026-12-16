# Ilha dos Cristais — Guia de implementação para LLM

> **Objetivo deste README:** orientar uma LLM de programação a analisar o repositório existente e implementar, de ponta a ponta, o jogo 3D descrito no roteiro acadêmico *Ilha dos Cristais — Trabalho Final: Desenvolvimento de um jogo 3D no Unity*.
>
> Este documento transforma o roteiro do aluno em uma especificação executável. Os requisitos obrigatórios e os parâmetros técnicos abaixo vêm do PDF fornecido. Onde o roteiro deixa decisões em aberto, este README instrui a LLM a inspecionar o projeto e tomar a decisão mais simples e compatível, sem inventar requisitos acadêmicos.

---

## 0. Início rápido — abrir, executar e gerar build

### Requisitos
- Unity **6000.3.22f1** com **Windows Build Support (Mono)** instalado.
- O repositório clonado e as dependências de cena disponíveis (abaixo).

### Dependências de cena (fora do Git)
A cena usa um subconjunto dos pacotes **Terrain Sample**, **Conifers [BOTD]** e **Starter Assets**. Por exigência do roteiro (não redistribuir assets de terceiros) e para manter o repositório leve, esses pacotes **não são versionados**. No laboratório, use uma das opções:

1. **Pacote pronto (recomendado):** copie `IlhaDosCristais_PacotesLab.zip` para a raiz do clone e extraia. O zip preserva os caminhos `Assets/TerrainSampleAssets`, `Assets/Forst` e `Assets/Starter Assets`.
2. **Asset Store:** importe Terrain Sample, Conifers [BOTD] e Starter Assets; aceite o TMP Essentials se solicitado.
3. Se alguma referência faltar, abra o menu **Ilha/Gerar Cena Autorada** para regenerar a cena (o gerador usa fallbacks quando um pacote não está presente).

### Abrir e executar
1. Abra o projeto no Unity 6000.3.22f1.
2. Abra `Assets/Scenes/Ilha.unity`.
3. Pressione **Play**.

### Controles
- **WASD / setas:** mover
- **Shift:** correr
- **Espaço:** pular
- **Mouse:** olhar
- **F1:** mostrar/ocultar FPS
- **Esc:** liberar cursor; pressionar de novo para sair
- **R:** reiniciar após vitória ou derrota

### Regra
- Colete os 10 cristais antes do tempo acabar (**120 s**). Se o tempo zerar, o jogador perde e pode reiniciar com **R**.

### Build e validação
- **Ilha/Build/Windows** → `Builds/Windows/IlhaDosCristais.exe`
- **Ilha/Build/Linux** → `Builds/Linux/IlhaDosCristais.x86_64`
- **Ilha/Validar Cena** → confere contagens, pipeline, jogador, terreno, água, UI e input.

### Estado de teste declarado
- Build **Windows** compilado neste ambiente com D3D11; o `.exe` **não foi executado em uma máquina Windows**.
- Build **Linux** executado fora do Editor (smoke test) sem exceções.
- Meta de **FPS > 30** não foi medida formalmente no laboratório.
- A cena e o TerrainData foram validados por rotina automatizada: 1 terreno, 10 cristais, 1 jogador, 1 câmera, 1 GameManager, 1 contador de FPS, 4 camadas de terreno, 3 protótipos de árvore e 5 detalhes `_Leve`.

---

## 1. Missão e contexto

Implemente um jogo 3D de exploração em terceira pessoa no Unity. O jogador deve percorrer uma ilha natural, encontrar e coletar todos os itens espalhados pelo cenário, contra o relógio. A referência visual é uma ilha com praia, floresta, montanha e mar; o item de coleta de referência é um cristal.

A implementação deve respeitar o nível de complexidade proposto na disciplina: personagem, câmera, item coletável, placar, cronômetro e tela de vitória. A maior parte do realismo deve vir da construção da cena no Editor do Unity: terreno, texturas, vegetação, água, céu, iluminação, neblina e pós-processamento.

**Prioridade absoluta:** cumprir todos os requisitos obrigatórios, manter o projeto abrindo e executando corretamente, preservar o trabalho já existente no repositório e entregar um build Windows testado. Não comece por funcionalidades extras.

### Repositório de destino

- URL: https://github.com/belemdebelem/trabalho-ilha.git
- O repositório já existe.
- Faça toda a implementação nesse repositório.
- Não crie outro repositório.
- Não substitua o histórico Git, não force push e não apague trabalho existente.
- Commits e pushs devem ser feitos nesse repositório, em commits pequenos e descritivos.
- A etapa do PDF intitulada **“Trabalhando em grupo” não é obrigatória**. Não implemente colaboração multiusuário nem tente organizar integrantes. As orientações de Git deste README existem apenas para trabalhar com segurança no repositório já existente.

---

## 2. Regras de execução para a LLM

Antes de alterar qualquer arquivo:

1. Inspecione o repositório inteiro: branch atual, status do Git, histórico recente, estrutura de pastas, arquivos Unity, cenas, scripts, `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt`, `.gitignore` e documentação.
2. Verifique se já existe um projeto Unity. Não crie outro projeto dentro dele se já houver um.
3. Identifique o que já está implementado e reutilize o que estiver correto.
4. Verifique se existem alterações locais não commitadas. **Nunca as descarte, sobrescreva ou reverta sem autorização.**
5. Confirme a versão do Unity e o pipeline de renderização. O alvo do roteiro é Unity **6000.3.22f1 (Unity 6.3)** com **Universal 3D (URP)**.
6. Faça um plano curto baseado no estado real do repositório e execute-o em etapas verificáveis.

### Restrições importantes

- Não presuma que os pacotes da Asset Store estão presentes no repositório.
- Não baixe, copie ou redistribua assets pagos ou protegidos.
- Não substitua os pacotes exigidos por dependências aleatórias sem necessidade.
- Se os assets necessários não estiverem disponíveis, procure primeiro no projeto e nos pacotes já instalados. Se ainda faltarem, documente exatamente o que o usuário precisa importar manualmente.
- Os pacotes de Asset Store citados no roteiro são grandes e devem ser tratados como dependências locais, não como arquivos para versionar no Git.
- Não adicione HDRP ao projeto. O pipeline alvo é URP.
- Não altere o escopo obrigatório para transformar o trabalho em um jogo complexo.
- Não deixe scripts com referências quebradas, objetos sem componentes necessários, campos obrigatórios vazios ou erros vermelhos no Console.
- Não declare que o jogo foi testado, compilado ou que o push foi concluído se isso não tiver sido realmente executado e confirmado.
- Não faça `git push --force`, `git reset --hard` ou operações destrutivas.
- Não versione `Library/`, `Temp/`, `Logs/`, `obj/` ou builds gerados.

### Estratégia de implementação

Trabalhe na ordem das sete etapas acadêmicas descritas neste documento. Ao terminar cada etapa:

1. Confira os critérios do checkpoint.
2. Execute validações possíveis.
3. Corrija os problemas encontrados antes de avançar.
4. Faça um commit com mensagem objetiva, se o repositório estiver em condição segura para commit.

Se uma tarefa exigir interação manual no Unity Editor (por exemplo, importar um pacote da Asset Store, pintar o terreno ou gerar um build em uma máquina Windows) e a LLM não tiver acesso ao Editor, não simule essa ação. Prepare os arquivos e instruções necessários, registre a pendência e continue com as partes que podem ser implementadas.

---

## 3. Configuração e dependências

### 3.1 Versão e projeto Unity

- Unity Editor: **6000.3.22f1 (Unity 6.3)**.
- Template: **Universal 3D (URP)**.
- Nome sugerido para o projeto: `IlhaDosCristais`.
- Cena principal sugerida: `Assets/Scenes/Ilha.unity`.
- Pasta para materiais, prefabs e recursos próprios: `Assets/Ilha/`.
- Pasta de scripts: `Assets/Scripts/`.
- Build Windows: pasta `Builds/` (não versionar).

Se o projeto existente estiver em uma versão diferente, não atualize nem faça downgrade automaticamente. Avalie compatibilidade, informe o risco e preserve a versão existente até que a mudança seja necessária e segura.

### 3.2 API gráfica

O roteiro recomenda Direct3D 11 para evitar instabilidade em GPUs mais simples:

- `Edit > Project Settings > Player > Other Settings`.
- Desmarcar `Auto Graphics API for Windows`.
- Remover `Direct3D12`, deixando `Direct3D11`.
- Reiniciar o Editor quando solicitado.

Aplique essa configuração quando o projeto for destinado a Windows e a configuração estiver disponível na versão instalada. Não altere configurações de outras plataformas sem motivo.

### 3.3 Pacotes de referência

Os três pacotes gratuitos citados no roteiro são:

| Pacote | Autor | Uso |
|---|---|---|
| First Person + Third Person \| Character Controllers | Unity Technologies | Personagem 3D, animações e sons de passos |
| Terrain Asset Pack \| Terrain Sample | Unity Technologies | Texturas, pincéis de relevo, grama e arbustos |
| Conifers [BOTD] | forst | Pinheiros |

**Atenção:** não usar o pacote antigo `Starter Assets: Character Controllers | URP` marcado como Deprecated. O roteiro indica o pacote `First Person + Third Person | Character Controllers` como substituto oficial.

Após importar os pacotes pelo `Window > Package Manager > My Assets`:

- Baixar e importar cada pacote.
- Para `Conifers [BOTD]`, selecionar **URP** no instalador e instalar o pacote correspondente.
- Se aparecer a opção de instalar dependências HDRP durante a importação do pacote de terreno, escolher `Skip`.
- Em `Package Manager > In Project`, verificar se `High Definition RP` foi instalado indevidamente. Se estiver presente, removê-lo e apagar `Assets/HDRPDefaultResources`, se existir.
- Conferir o Console após as importações.

O PDF informa que esses pacotes podem ocupar quase 2 GB e que sua importação pode levar bastante tempo. A LLM deve prever esse cenário e não tratar uma importação demorada como travamento automaticamente.

### 3.4 `.gitignore`

Preserve as regras existentes e acrescente, se ainda não existirem, as exclusões indicadas pelo roteiro:

```gitignore
# Pacotes da Asset Store: cada computador importa localmente
/Assets/TerrainSampleAssets/
/Assets/TerrainSampleAssets.meta
/Assets/Forst/
/Assets/Forst.meta
/Assets/Starter Assets/
/Assets/Starter Assets.meta

# Builds locais
/Builds/
```

Mantenha também as exclusões padrão de projetos Unity, incluindo `Library/`, `Temp/`, `Logs/`, `obj/` e arquivos temporários de IDE.

Como os pacotes grandes não serão versionados, inclua no README do projeto instruções claras para importá-los em cada computador. Não remova arquivos de assets já versionados sem verificar sua origem e uso.

---

## 4. Requisitos obrigatórios — critérios de aceite

O jogo só estará funcionalmente completo quando cumprir **todos** os itens abaixo.

| Requisito | Critério verificável |
|---|---|
| Terreno moldado | Relevo com morros, montanha e/ou vales criado com ferramentas de Terrain |
| Texturas | Pelo menos 3 texturas diferentes, aplicadas de modo coerente com o terreno |
| Vegetação | Árvores, grama e plantas espalhadas pelo cenário |
| Atmosfera | Céu configurado, luz solar com sombras, neblina e pós-processamento |
| Água ou limite natural | Mar, lago ou limite natural; se o jogador cair, retorna ao início |
| Personagem 3D | Anda, corre, pula e tem animações |
| Câmera | Terceira pessoa, acompanha o jogador e é controlada pelo mouse |
| Coletáveis | No mínimo 8 itens distribuídos pelo mapa; desaparecem ao toque do jogador |
| Placar | Exibe quantidade coletada e total |
| Cronômetro | Exibe o tempo de jogo |
| Vitória | Ao coletar todos os itens, mostra tela de vitória e tempo final |
| Reinício | Após vencer, a tecla `R` reinicia a fase |
| Mouse e saída | `Esc` solta o mouse; com o mouse solto, outro `Esc` sai do jogo; clique esquerdo prende o mouse novamente |
| Executável | Build Windows executável no computador do laboratório |

O PDF estabelece que o jogo deve ser apresentado rodando no laboratório. Também recomenda testar no computador mais fraco do grupo e manter desempenho acima de **30 FPS** no build final.

### Escopo por tamanho de grupo

O roteiro original define:

- Individual: somente os requisitos obrigatórios.
- Dupla: requisitos obrigatórios + pelo menos 1 item opcional.
- Trio: requisitos obrigatórios + pelo menos 2 itens opcionais.

A quantidade de integrantes não foi informada neste README. Portanto, **não assuma opcionais como obrigatórios**. Implemente primeiro o núcleo obrigatório. Se o usuário confirmar que o trabalho é em dupla ou trio, selecione a quantidade correspondente de opcionais da seção 11 deste documento.

---

## 5. Estrutura de cena e organização sugerida

Use a estrutura existente se ela já estiver organizada. Caso seja necessário criar uma estrutura, prefira:

```text
Assets/
├── Scenes/
│   └── Ilha.unity
├── Scripts/
│   ├── PlayerController.cs
│   ├── CameraSeguir.cs
│   ├── Cristal.cs
│   ├── GameManager.cs
│   ├── AguaAnimada.cs          # opcional
│   └── ContadorFPS.cs          # recomendado pelo roteiro
├── Ilha/
│   ├── Materials/
│   ├── Prefabs/
│   └── Textures/
└── Settings/
```

Organize a Hierarchy de forma legível. Uma organização possível:

```text
Ilha
├── Terreno
├── Mar
├── Sol
├── Wind Zone
├── Pos Processamento
├── Jogador
├── Cristais
│   ├── Cristal_01
│   ├── Cristal_02
│   └── ...
├── Interface
│   ├── TextoPontos
│   ├── TextoTempo
│   └── PainelVitoria
└── GameManager
```

Não crie objetos duplicados se já existirem equivalentes na cena.

---

## 6. Etapa 1 — Projeto e terreno

**Objetivo:** garantir o projeto URP, dependências e uma ilha com praia, áreas planas e pelo menos uma montanha.

### 6.1 Cena

- Criar ou reutilizar uma cena `Basic (URP)`.
- Salvar como `Assets/Scenes/Ilha.unity`.
- Criar a pasta `Assets/Ilha/`.
- Criar um objeto `Terrain` e renomear para `Terreno`.

### 6.2 Configuração do Terrain

No `Terrain Settings`:

| Propriedade | Valor |
|---|---:|
| Terrain Width | 400 |
| Terrain Length | 400 |
| Terrain Height | 50 |
| Heightmap Resolution | 513 |
| Position | (-200, -3, -200) |

Com isso, o centro do terreno fica em `(0, 0, 0)` e o solo começa 3 metros abaixo do nível do mar, que ficará em `Y = 0`.

### 6.3 Modelagem

Usar as ferramentas de Terrain:

1. `Raise or Lower Terrain`: pincel redondo e macio, tamanho entre 100 e 150, opacidade entre 20 e 30. Elevar a região central em várias passadas para formar a ilha, com aproximadamente 6 a 15 metros de altura.
2. Manter as bordas do Terrain baixas para representar o fundo do mar.
3. `Stamp Terrain`: usar `Terrainstamp_Mountain01_Brush`, tamanho aproximado 160 e `Stamp Height` próximo de 35 para formar uma montanha.
4. Opcionalmente, usar `Terrainstamp_Hills01_Brush` ou `Terrainstamp_Rollinghills01_Brush`, com altura entre 5 e 10, para colinas.
5. `Smooth Height`: suavizar quinas e manter praias com inclinação caminhável.

### Checkpoint da etapa 1

- Projeto URP e dependências importadas.
- Nenhum erro vermelho no Console.
- Ilha com praia em volta, áreas planas e ao menos uma montanha.
- O relevo deve permitir circulação do personagem.

---

## 7. Etapa 2 — Texturas do terreno

**Objetivo:** pintar o Terrain com texturas realistas e coerentes.

Adicionar Terrain Layers em `Paint Terrain > Paint Texture > Edit Terrain Layers > Add Layer`:

1. `Grass_A_TerrainLayer` — camada inicial, preenche o terreno.
2. `Sand_TerrainLayer` — areia.
3. `Rock_TerrainLayer` — rocha.
4. `Grass_Soil_TerrainLayer` — grama com terra.

Aplicação:

- Pintar areia em uma faixa ao redor da ilha, nas partes baixas próximas ao mar.
- Pintar rocha nas encostas íngremes e no topo da montanha.
- Pintar manchas de grama com terra usando opacidade baixa para quebrar a repetição da grama.
- Se a textura formar padrão repetitivo/xadrez, ajustar `Tile Size` (por exemplo, entre 2 e 4).

### Checkpoint da etapa 2

O terreno deve apresentar pelo menos três texturas diferentes; a referência usa grama, areia, rocha e terra, distribuídas de acordo com o relevo.

---

## 8. Etapa 3 — Árvores, grama e desempenho

**Objetivo:** distribuir vegetação sem tornar o jogo pesado.

### 8.1 Árvores

Em `Paint Trees > Edit Trees > Add Tree`:

- Usar o prefab `PF Conifer Medium BOTD URP`, localizado no pacote Conifers em `Assets/Forst/Conifers [BOTD]/Render Pipeline Support/URP/Prefabs`.
- Adicionar também as variações `Small` e `Tall`.
- Ajustar `Brush Size` para aproximadamente 40 e `Tree Density` para aproximadamente 30.
- Ativar `Random Tree Height` e `Random Tree Width`.
- Pintar grupos de árvores, deixando áreas abertas para exploração.
- Não colocar árvores na areia nem nas encostas rochosas.

Criar `GameObject > 3D Object > Wind Zone` e configurar:

- `Main = 0.6`
- `Turbulence = 0.4`

### 8.2 Grama e plantas

Em `Paint Details > Edit Details > Add Detail Mesh`:

- Adicionar `Grass_A` a partir de `Assets/TerrainSampleAssets/Prefabs`.
- Configurar `Min/Max Width` e `Min/Max Height` entre 1.6 e 2.4.
- Marcar `Use GPU Instancing`.
- Repetir para `Grass_B`, `Fern_A`, `Plant_B` e `Bush_A`.
- Para as outras plantas, usar tamanho entre 2 e 3.
- Pintar com `Opacity` e `Target Strength` baixos, entre 0.2 e 0.4.

### 8.3 Otimização da vegetação

A grama é apontada pelo roteiro como o elemento de maior custo. O roteiro apresenta os seguintes resultados de referência em notebook com NVIDIA MX150:

| Configuração | FPS observado no roteiro |
|---|---:|
| Grama original, distância 60 m e muita grama | 8 FPS |
| Sem grama | 68 FPS |
| Grama leve, metade da densidade, distância 30 m e 2 cascatas de sombra | 51 FPS (29 FPS em Full HD) |

Configurações recomendadas:

- Terrain `Detail Distance = 30`.
- `Tree Distance = 400`.
- `Billboard Start = 80`.
- Reduzir a densidade de grama e evitar pintar áreas inteiras com alta concentração.
- Usar sombras com duas cascatas e distância máxima de 60 m.

Para criar a versão leve da grama:

1. Criar em `Assets/Ilha` o material `Grama_A_Leve`.
2. Shader: `Universal Render Pipeline/Simple Lit`.
3. `Render Face = Both`.
4. Ativar `Alpha Clipping`, com threshold 0.5.
5. Em `Base Map`, usar a textura `Grass_A_BaseColor`.
6. Desativar `Specular Highlights`.
7. Ativar `Enable GPU Instancing`.
8. Duplicar o prefab `Grass_A`, mover a cópia para `Assets/Ilha` e renomear para `Grass_A_Leve`.
9. Aplicar o material leve e configurar `Cast Shadows = Off`.
10. Repetir para as demais plantas usadas, com suas respectivas texturas `..._BaseColor`.
11. Em `Edit Details`, substituir cada prefab original pela respectiva versão `_Leve`.

### Checkpoint da etapa 3

- Florestas, campos de grama e plantas distribuídos.
- Vegetação não bloqueia indevidamente as rotas.
- Jogo roda de forma fluida no modo Play.
- Testar especialmente no computador de menor desempenho disponível.

---

## 9. Etapa 4 — Mar, céu, luz e atmosfera

**Objetivo:** compor a atmosfera visual da ilha.

### 9.1 Água

Textura de ondas:

1. Localizar `Clouds_Heightmap` em `Assets/TerrainSampleAssets/Textures/Heightmaps`.
2. Duplicar para `Assets/Ilha/` com o nome `Ondas_Normal`.
3. Configurar `Texture Type = Normal map`.
4. Marcar `Create from Grayscale`.
5. `Bumpiness = 0.08`.
6. `Wrap Mode = Repeat`.
7. Aplicar.

Material `Agua`:

- Shader: `Universal Render Pipeline/Lit`.
- `Surface Type = Transparent`.
- Base Map: RGB `(26, 82, 92)`, Alpha aproximado 210.
- `Smoothness = 0.93`.
- Normal Map: `Ondas_Normal`, intensidade 0.6.
- Tiling: `40 x 40`.

Plano do mar:

- `GameObject > 3D Object > Plane`.
- Nome: `Mar`.
- Position `(0, 0, 0)`.
- Scale `(300, 1, 300)`.
- Aplicar o material `Agua`.
- Remover `Mesh Collider`.
- Desativar `Cast Shadows`.

### 9.2 Sol

Na `Directional Light`, renomear para `Sol` e configurar:

- Rotation `(32, -35, 0)`.
- Cor RGB `(255, 237, 209)`.
- Intensity `1.6`.
- `Shadow Type = Soft Shadows`.

### 9.3 Céu

Criar material `Ceu`, shader `Skybox/Procedural`:

- Sun Size `0.035`.
- Sun Size Convergence `6`.
- Atmosphere Thickness `0.85`.
- Sky Tint RGB `(115, 140, 179)`.
- Ground RGB `(51, 89, 102)`.
- Exposure `1.25`.

Em `Window > Rendering > Lighting > Environment`:

- `Skybox Material = Ceu`.
- `Sun Source = Sol`.

### 9.4 Neblina

Em `Lighting > Environment > Other Settings`:

- Ativar `Fog`.
- Cor RGB `(179, 201, 219)`.
- Mode `Exponential Squared`.
- Density `0.0016`.

### 9.5 Pós-processamento

Criar `GameObject > Volume > Global Volume`, nome `Pos Processamento`, e criar um Profile.

Adicionar:

- Tonemapping: Mode `ACES`.
- Bloom: Threshold `1`, Intensity `0.6`, Scatter `0.65`.
- Color Adjustments: Post Exposure `0.15`, Contrast `12`, Saturation `12`.
- Vignette: Intensity `0.22`.

Na `Main Camera`:

- Ativar `Post Processing`.
- Anti-aliasing `SMAA`.
- Projection Far `1500`.

### 9.6 Sombras

Em `Assets/Settings/PC_RPAsset`:

- Shadows Max Distance `60`.
- Cascade Count `2`.

### 9.7 Primeiro build de teste

Em `File > Build Profiles > Windows`:

- Adicionar a cena `Ilha` em `Scene List` usando `Add Open Scenes`.
- Desmarcar cenas que não fazem parte do jogo.
- Gerar o build na pasta `Builds/`.

O primeiro build pode demorar por causa da compilação de shaders da grama e das árvores. O roteiro relata cerca de 30 minutos em um notebook de teste. Faça esse build antecipadamente; não cancele apenas porque parece demorado.

### Checkpoint da etapa 4

- Mar, céu, sol com sombras, neblina e pós-processamento configurados.
- Build de teste Windows gerado com sucesso.

---

## 10. Etapa 5 — Personagem e câmera

**Objetivo:** permitir explorar a ilha com um personagem animado em terceira pessoa.

### 10.1 Personagem

Usar o modelo:

`Assets/Starter Assets/Runtime/ThirdPersonController/Character/Models/Armature.fbx`

Configuração:

- Nome na cena: `Jogador`.
- Tag: `Player`.
- Posicionar em área plana, um pouco acima do chão.
- Animator:
  - Controller: `StarterAssetsThirdPerson`.
  - Avatar: `ArmatureAvatar`.
  - Desmarcar `Apply Root Motion`.
- Adicionar `Character Controller`:
  - Center `(0, 0.93, 0)`.
  - Radius `0.28`.
  - Height `1.8`.
  - Slope Limit `50`.
  - Step Offset `0.3`.

Criar `Assets/Scripts/PlayerController.cs` e anexar ao objeto `Jogador`.

O script deve implementar:

- Movimento com WASD ou setas.
- Corrida enquanto Shift estiver pressionado.
- Pulo com Espaço.
- Movimento relativo à direção horizontal da câmera.
- Rotação suave do personagem para a direção do movimento.
- Gravidade e colisão usando `CharacterController`.
- Retorno à posição inicial quando o jogador cair abaixo da altura mínima.
- Atualização dos parâmetros do Animator.
- Eventos de som de passos e aterrissagem, mesmo que os clipes de áudio não sejam atribuídos.

Valores iniciais do roteiro:

| Campo | Valor |
|---|---:|
| velocidadeAndar | 2 |
| velocidadeCorrer | 5.3 |
| velocidadeGiro | 10 |
| alturaPulo | 1.2 |
| gravidade | -15 |
| alturaMinima | -1.5 |
| volumeSons | 0.5 |

O roteiro utiliza o novo Input System e as ações existentes em `InputSystem.actions`:

- `Player/Move`
- `Player/Jump`
- `Player/Sprint`

Não crie um segundo sistema de input conflitante. Antes de codificar, verifique se o pacote de personagem e o asset de ações estão importados e configurados. Se as ações não estiverem disponíveis, resolva a configuração do Input System de forma compatível e documente a alteração.

Parâmetros de Animator usados pelo roteiro:

- Float `Speed`.
- Float `MotionSpeed`.
- Bool `Grounded`.
- Bool `Jump`.
- Bool `FreeFall`.

O script precisa conter os métodos `OnFootstep(AnimationEvent evento)` e `OnLand(AnimationEvent evento)`, pois os Animation Events do personagem podem chamá-los. O `PlayerController` deve ficar no mesmo GameObject que o Animator para receber esses eventos.

Sons indicados no pacote:

- `Player_Footstep_01` até `Player_Footstep_10`.
- `Player_Land`.

Atribua-os aos campos correspondentes se estiverem disponíveis. Sons são parte da configuração recomendada do personagem; não deixe referências inválidas caso os clipes não existam.

### 10.2 Câmera em terceira pessoa

Criar `Assets/Scripts/CameraSeguir.cs` e anexar à `Main Camera`.

Configuração inicial:

| Campo | Valor |
|---|---:|
| distancia | 5 |
| alturaDoFoco | 1.5 |
| sensibilidade | 0.15 |
| anguloMinimo | -20 |
| anguloMaximo | 70 |
| giroVertical inicial | 15 |

- Arrastar o `Jogador` para o campo `Alvo`.
- Usar a ação `Player/Look` do Input System.
- A câmera deve seguir o jogador em `LateUpdate`.
- O mouse controla os giros horizontal e vertical.
- Limitar o ângulo vertical entre -20 e 70 graus.
- Prender e ocultar o cursor ao iniciar a partida.
- Usar `Physics.Linecast` entre o foco do jogador e a posição desejada da câmera para aproximá-la quando houver obstáculo, evitando atravessar morros e árvores.

### Checkpoint da etapa 5

- Personagem anda, corre e pula.
- Animações correspondentes funcionam.
- Câmera acompanha e gira com o mouse.
- Quedas no mar fundo ou para fora do mapa retornam o jogador ao ponto inicial.
- Não há erros de referência ou de Input System no Console.

---

## 11. Etapa 6 — Itens coletáveis

**Objetivo:** criar os itens que o jogador deve encontrar. O roteiro chama o item de referência de `Cristal`.

### 11.1 Script `Cristal.cs`

Criar em `Assets/Scripts/Cristal.cs`.

Comportamento obrigatório:

- Expor um evento `Coletado` para notificar o GameManager.
- Girar continuamente no eixo vertical.
- Flutuar suavemente usando uma função seno.
- Detectar o jogador com `OnTriggerEnter`.
- Garantir que o item seja coletado apenas uma vez.
- Tocar som de coleta se houver um clipe atribuído.
- Disparar o evento e destruir o objeto ao ser coletado.

Parâmetros iniciais:

| Campo | Valor |
|---|---:|
| velocidadeGiro | 90 graus/s |
| alturaFlutuar | 0.25 |
| velocidadeFlutuar | 2 |

A colisão deve ser um Collider com `Is Trigger` ativado. O código deve reconhecer o jogador por meio do componente `PlayerController`, conforme o roteiro.

### 11.2 Montagem visual do prefab

Criar um objeto vazio `Cristal`:

- Adicionar `Box Collider`.
- Marcar `Is Trigger`.
- Size `(1.2, 1.6, 1.2)`.
- Adicionar o script `Cristal`.

Como filho, criar um Cube chamado `Forma`:

- Remover o Box Collider do cubo.
- Rotation `(45, 0, 45)`.
- Scale `(0.45, 0.7, 0.45)`.

Material `Cristal` (URP/Lit):

- Base Map RGB `(13, 153, 217)`.
- Smoothness `0.9`.
- Ativar Emission.
- Cor de emissão RGB `(26, 179, 255)`.
- Intensidade de emissão `0.5`.

Adicionar uma Point Light filha chamada `Brilho`:

- Cor RGB `(77, 217, 255)`.
- Range `5`.
- Intensity `3`.
- Shadow Type `No Shadows`.

Criar um prefab em `Assets/Ilha/Prefabs/` ou pasta equivalente existente.

### 11.3 Distribuição

- Colocar **no mínimo 8 cristais** no mapa. O roteiro usa 10 como exemplo.
- Distribuir em áreas diferentes: floresta, praia, atrás de morros e topo da montanha.
- Posicionar aproximadamente 1.2 m acima do chão.
- Organizar instâncias em um GameObject vazio `Cristais`.
- Verificar se cada cristal possui collider Trigger ativo e se o jogador possui `PlayerController`.

### Checkpoint da etapa 6

- Existem pelo menos 8 itens espalhados pelo cenário.
- Eles giram e flutuam.
- Cada item desaparece ao ser tocado pelo jogador.
- A coleta não dispara mais de uma vez por item.

---

## 12. Etapa 7 — Placar, cronômetro, vitória e build final

**Objetivo:** finalizar o ciclo de jogo e gerar o executável.

### 12.1 Interface

Criar UI com TextMeshPro:

1. `GameObject > UI > Text - TextMeshPro`.
2. Se solicitado, importar `TMP Essentials`.
3. Renomear o Canvas para `Interface`.
4. Canvas Scaler:
   - UI Scale Mode: `Scale With Screen Size`.
   - Reference Resolution: `1920 x 1080`.
   - Match: `0.5`.

Elementos:

**TextoPontos**
- Canto superior esquerdo.
- Font Size 48.
- Negrito.
- Cor branca.
- Outline preto no material do texto.

**TextoTempo**
- Canto superior direito.
- Font Size 48.
- Alinhado à direita.
- Estilo equivalente ao TextoPontos.

**PainelVitoria**
- UI Image esticada para ocupar a tela.
- Fundo preto com Alpha aproximado 150.
- Dentro, `TextoVitoria` centralizado, Font Size 64.
- Painel começa desativado.

### 12.2 GameManager

Criar GameObject vazio `GameManager` e script `GameManager.cs`.

Referências serializadas necessárias:

- `TMP_Text textoPontos`.
- `TMP_Text textoTempo`.
- `GameObject painelVitoria`.
- `TMP_Text textoVitoria`.

No início:

- Encontrar todos os componentes `Cristal` da cena.
- Definir `totalCristais` com a quantidade encontrada.
- Inscrever `OnCristalColetado` no evento `Coletado` de cada cristal.
- Desativar o painel de vitória.
- Atualizar o placar inicial.

Durante a partida:

- Atualizar o cronômetro usando `Time.deltaTime`.
- Exibir o tempo no formato `mm:ss`.
- Exibir os pontos como `Cristais: coletados/total`.

Ao coletar:

- Incrementar pontos.
- Atualizar o placar.
- Quando `pontos == totalCristais`:
  - Marcar estado de vitória.
  - Parar de incrementar o cronômetro.
  - Ativar o painel de vitória.
  - Mostrar mensagem de vitória e tempo final.
  - Orientar o jogador a apertar `R` para jogar novamente.

### 12.3 Controles de mouse e saída

O GameManager também deve controlar:

- `Esc` com cursor preso: liberar o cursor e torná-lo visível.
- `Esc` com cursor já liberado: sair do jogo.
- Clique esquerdo quando cursor estiver liberado: prender e ocultar novamente.
- Depois da vitória, `R`: recarregar a cena atual.

Para sair:

- No Editor, parar o Play Mode usando `UnityEditor.EditorApplication.isPlaying = false` dentro de uma diretiva `#if UNITY_EDITOR`.
- No executável, usar `Application.Quit()`.

Use o novo Input System conforme o roteiro (`Keyboard.current` e `Mouse.current`) e trate referências nulas de dispositivos para evitar exceções.

### 12.4 Formatação do tempo

Converter segundos para `mm:ss`:

- Minutos: `(int)(segundos / 60)`.
- Segundos restantes: `(int)(segundos % 60)`.
- Exemplo: 75 segundos → `01:15`.

### 12.5 Água animada (opcional)

O PDF sugere o script `AguaAnimada.cs` no objeto `Mar` para deslocar lentamente a textura do Normal Map:

- Velocidade inicial `(0.01, 0.005)`.
- Obter uma instância do material do Renderer.
- Atualizar o offset da propriedade `_BumpMap` usando `Time.time`.

Só implementar se o material de água estiver usando essa propriedade e a animação não causar problemas visuais ou de desempenho.

### 12.6 Contador de FPS

O PDF recomenda `ContadorFPS.cs` anexado ao `GameManager`:

- Tecla `F1` alterna mostrar/esconder.
- Calcular FPS em intervalos de aproximadamente 0.5 segundo.
- Usar `Time.unscaledDeltaTime`.
- Mostrar o valor na tela com `OnGUI`.
- Usar para otimizar o jogo e buscar desempenho acima de 30 FPS no computador de apresentação.

### 12.7 Build final

Em `File > Build Profiles > Windows`:

1. Confirmar a cena `Ilha` na Scene List.
2. Gerar o build na pasta `Builds/`.
3. Abrir o executável diretamente, fora do Editor.
4. Jogar do início ao fim e validar coleta, cronômetro, vitória, reinício e controles.
5. Testar no computador do laboratório, se disponível.
6. Confirmar desempenho acima de 30 FPS no ambiente de apresentação.

### Checkpoint da etapa 7

- Placar e cronômetro funcionam.
- A tela de vitória mostra o tempo final.
- `R` reinicia após vencer.
- `Esc` libera o mouse; clique esquerdo prende novamente; outro `Esc` sai.
- Build Windows abre e roda acima de 30 FPS no computador de apresentação.
- Console sem erros vermelhos.

---

## 13. Itens opcionais do roteiro

**Não implementar antes de concluir e validar todos os requisitos obrigatórios.** A quantidade exigida depende do tamanho do grupo (ver seção 4).

### 13.1 Inimigo que persegue (NavMesh)

- Adicionar `NavMesh Surface` ao Terrain e executar `Bake`.
- Criar um inimigo, por exemplo uma cápsula vermelha.
- Adicionar `Nav Mesh Agent`.
- Adicionar `Capsule Collider` com `Is Trigger`.
- Adicionar Rigidbody com `Is Kinematic`.
- Criar script `Inimigo.cs` com referência `alvo` para o Jogador e `distanciaVisao = 15`.
- Enquanto a distância ao jogador for menor que a distância de visão, chamar `SetDestination(alvo.position)`.
- Fora do alcance, chamar `ResetPath()`.
- Se tocar no jogador, recarregar a cena.

A LLM deve verificar se o pacote/componente NavMesh necessário está disponível na versão Unity do projeto antes de implementar. Não introduzir dependências incompatíveis.

### 13.2 Recorde de tempo

Usar `PlayerPrefs` para persistir o melhor tempo entre sessões:

- Chave: `"recorde"`.
- Valor padrão: `float.MaxValue`.
- Ao vencer, se o tempo atual for menor que o recorde, atualizar e salvar.
- Exibir o recorde na tela de vitória.

### 13.3 Ciclo de dia e noite

Script `DiaNoite.cs` anexado ao Sol:

- `grausPorSegundo = 2`.
- Rotacionar lentamente em torno do eixo X.
- A mudança de cor do céu e da neblina pode ser acrescentada, mas não é necessária para o item básico descrito.

### 13.4 Outras ideias listadas no PDF

- Menu inicial com botões Jogar e Sair (segunda cena).
- Música de fundo.
- Som do mar próximo à praia usando Audio Source 3D.
- Som ao coletar.
- Cristal raro que vale mais pontos ou concede mais tempo.
- Limite de tempo e derrota quando o tempo acabar.
- Minimapa com segunda câmera vista de cima e Render Texture na interface.
- Construções: ponte, cais, cabana ou farol.
- Partículas: brilho ao coletar, pássaros e folhas caindo.

Essas ideias são sugestões, não requisitos universais. Escolher apenas as necessárias para atender ao número de integrantes e ao tempo disponível.

---

## 14. Testes e validação final

A LLM deve manter uma lista de verificação e marcar apenas itens realmente verificados.

### 14.1 Testes funcionais

- [ ] A cena principal abre sem erros.
- [ ] O jogador aparece em posição válida, acima do terreno.
- [ ] WASD/setas movimentam o personagem.
- [ ] Shift faz correr.
- [ ] Espaço faz pular.
- [ ] O personagem gira na direção do movimento.
- [ ] Animações de movimento, salto e queda funcionam.
- [ ] A câmera acompanha o jogador.
- [ ] O mouse controla a câmera.
- [ ] A câmera não atravessa facilmente o terreno/obstáculos.
- [ ] Cair abaixo da altura mínima retorna o jogador ao início.
- [ ] Existem pelo menos 8 itens coletáveis.
- [ ] Os itens giram e flutuam.
- [ ] Cada item desaparece quando coletado.
- [ ] O placar começa em zero e mostra coletados/total.
- [ ] O cronômetro inicia e atualiza.
- [ ] O cronômetro para ao vencer.
- [ ] A vitória ocorre somente após coletar todos os itens.
- [ ] A tela de vitória mostra o tempo final.
- [ ] `R` reinicia a fase depois da vitória.
- [ ] `Esc` libera o cursor.
- [ ] Clique esquerdo prende o cursor novamente.
- [ ] Um segundo `Esc`, com cursor livre, encerra o executável.

### 14.2 Testes visuais e de desempenho

- [ ] Terrain tem relevo visível.
- [ ] Há pelo menos 3 texturas coerentes.
- [ ] Há árvores, grama e plantas.
- [ ] Mar/limite natural está visível.
- [ ] Céu e iluminação estão configurados.
- [ ] Sombras estão habilitadas.
- [ ] Neblina está habilitada.
- [ ] Pós-processamento está aplicado.
- [ ] FPS medido com `F1`.
- [ ] Desempenho acima de 30 FPS no computador de apresentação, quando testado.

### 14.3 Build e repositório

- [ ] Build Windows gerado.
- [ ] Executável testado fora do Unity.
- [ ] Cena correta incluída no Build Profile.
- [ ] Nenhum erro vermelho no Console.
- [ ] `.gitignore` exclui arquivos temporários e builds.
- [ ] Dependências externas e passos de importação documentados.
- [ ] Alterações commitadas e enviadas ao repositório remoto, se houver autorização e acesso.
- [ ] Nenhum segredo, token, chave ou credencial foi commitado.

---

## 15. Solução de problemas baseada no roteiro

| Problema | Verificações e correção |
|---|---|
| Objetos magenta/rosa | Material feito para outro pipeline. Usar prefabs URP; para outros pacotes, avaliar `Window > Rendering > Render Pipeline Converter`. |
| Árvores magenta ou erro de shader `CTI` | Executar novamente o instalador `Window > Forst > Install Conifers Package`, escolher URP e instalar. |
| Unity fecha / `D3D12 device removed` | Configurar Direct3D11 como API gráfica para Windows. |
| High Definition RP aparece em `In Project` | Remover HDRP e apagar `Assets/HDRPDefaultResources`, se existir. |
| Jogo lento | Medir com F1; reduzir Detail Distance para 30 ou menos; usar grama leve; reduzir densidade; sombras com 2 cascatas e distância 60 m. |
| Grama não aparece | Verificar Detail Distance maior que zero, tamanho dos detalhes e Target Strength. O roteiro observa que os tufos originais têm cerca de 30 cm e recomenda escala entre 1.6 e 2.4. |
| Personagem em pose T ou deslizando | Conferir Animator Controller e Avatar; desmarcar Apply Root Motion. |
| `AnimationEvent 'OnFootstep' has no receiver` | PlayerController deve estar no mesmo GameObject que o Animator e conter `OnFootstep` e `OnLand`. |
| Personagem atravessa o chão | Posicionar Jogador um pouco acima do terreno e conferir Character Controller Center `(0, 0.93, 0)`. |
| Cristal não coleta | Box Collider com Is Trigger ativo e PlayerController no jogador. |
| `NullReferenceException` no GameManager | Conferir se os campos de textos e painel foram atribuídos no Inspector. |
| Texto não aparece ou letras quadradas | Importar `Window > TextMeshPro > Import TMP Essential Resources`. |
| Mouse preso e não consegue mexer na janela | `Esc` libera; clique no jogo prende novamente. No executável, `Alt+Enter` alterna entre tela cheia e janela. |
| Build demora muito | Pode ser compilação inicial de shaders de grama e árvores; fazer o primeiro build com antecedência. |
| Projeto grande para enviar | Compartilhar `Assets`, `Packages` e `ProjectSettings`; os pacotes grandes da Asset Store podem ser importados localmente. |
| Unity trava ou cena some em pasta sincronizada | Trabalhar em pasta local. Não abrir/salvar o projeto diretamente dentro de Google Drive, OneDrive ou Dropbox; usar nuvem apenas para guardar ZIP. |

---

## 16. Git: trabalhar no repositório existente

A colaboração em grupo do PDF é opcional e não deve ser tratada como requisito do jogo. Entretanto, este projeto já possui um repositório remoto e o trabalho deve permanecer nele.

Procedimento seguro:

1. Conferir `git status`, branch atual e remote configurado.
2. Se ainda não houver clone local, clonar `https://github.com/belemdebelem/trabalho-ilha.git`.
3. Não sobrescrever arquivos existentes; comparar antes de criar ou substituir.
4. Trabalhar em commits pequenos, por etapa ou conjunto lógico.
5. Antes de cada commit, revisar `git diff` e `git status`.
6. Não incluir `Library/`, `Temp/`, `Logs/`, `obj/`, `Builds/` nem os pacotes de Asset Store ignorados.
7. Não adicionar credenciais, tokens ou arquivos pessoais.
8. Fazer push para a branch apropriada somente se houver autenticação e permissão.
9. Se houver conflito ou divergência remota, parar e analisar; nunca usar force push para “resolver”.
10. Ao final, informar os hashes dos commits e o resultado real do push.

Mensagens de commit sugeridas:

- `chore: preparar projeto Unity URP`
- `feat: criar terreno e relevo da ilha`
- `feat: adicionar texturas e vegetacao`
- `feat: configurar mar e atmosfera`
- `feat: implementar personagem e camera`
- `feat: adicionar itens coletaveis`
- `feat: implementar placar e vitoria`
- `build: preparar versao Windows`

---

## 17. Apresentação acadêmica

A avaliação descrita no PDF é feita pela apresentação no laboratório; o roteiro informa que não é necessário entregar outro arquivo. O executável deve estar pronto para rodar no computador de apresentação.

Duração aproximada:

| Formação | Tempo |
|---|---:|
| Individual | 5 minutos |
| Dupla | 7 minutos |
| Trio | 10 minutos |

Roteiro sugerido pelo PDF:

1. **Abertura (30 s):** nome do jogo, integrantes e contribuição de cada um.
2. **Jogo rodando (2 a 4 min):** abrir o executável (não o Editor), mostrar o cenário, coletar itens e chegar à vitória.
3. **Bastidores (1 a 3 min):** mostrar no Unity uma decisão de cenário (terreno, água, luz etc.) e explicar um script.
4. Mostrar os opcionais, se houver.
5. Explicar uma dificuldade encontrada e como foi resolvida.
6. Preparar todos para responder perguntas sobre qualquer parte do código.

Todos os participantes devem saber explicar o código, mesmo que tenham dividido tarefas.

---

## 18. Entrega esperada da LLM

Ao concluir, deixe no repositório:

1. Projeto Unity funcional, preservando a estrutura já existente.
2. Cena principal `Ilha.unity` ou a cena equivalente já adotada pelo projeto.
3. Scripts completos e organizados.
4. Prefab do item coletável e referências necessárias configuradas.
5. Interface, placar, cronômetro e vitória funcionais.
6. Configurações de terreno, materiais e atmosfera implementadas tanto quanto os assets disponíveis permitirem.
7. `README.md` do projeto com instruções de abertura, dependências, controles, execução e build.
8. `.gitignore` adequado ao Unity.
9. Build Windows em `Builds/` localmente, se o ambiente permitir; não versionar o build sem solicitação expressa.
10. Relatório final objetivo com:
   - O que foi implementado.
   - O que foi testado e como.
   - O que não pôde ser testado.
   - Assets/pacotes que ainda precisam ser importados manualmente.
   - Como abrir e executar o projeto.
   - Como gerar o build Windows.
   - Commits criados e confirmação real do push.

### Condição de conclusão

Não considere o trabalho concluído apenas porque os scripts foram escritos. O projeto precisa abrir no Unity, a cena precisa estar configurada, os objetos precisam ter suas referências atribuídas, os requisitos precisam ser testados e o build Windows precisa ser executado fora do Editor quando houver ambiente Windows disponível.

Se a LLM não tiver acesso a Unity Editor ou Windows, deve concluir tudo o que for possível no repositório, deixar instruções precisas para as ações manuais restantes e declarar claramente essas limitações. **Não inventar resultados de testes ou builds.**

---

## 19. Fonte e fidelidade ao roteiro

Este README foi estruturado a partir do PDF **“Ilha dos Cristais — Trabalho Final — Desenvolvimento de um jogo 3D no Unity”**, de 28 páginas, fornecido pelo usuário.

A organização em sete etapas, os requisitos obrigatórios, a versão do Unity, os pacotes, os valores de terreno/atmosfera, os controles, os scripts descritos, os itens opcionais, os checkpoints, a apresentação e a tabela de solução de problemas seguem o material acadêmico.

As únicas adaptações são instruções operacionais para uma LLM trabalhar com segurança no repositório Git já existente, inspecionar o estado real do projeto, não sobrescrever trabalho prévio e distinguir ações automatizáveis de ações que dependem do Unity Editor ou de uma máquina Windows.
