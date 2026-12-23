# DailySchedulingSystem

## Registro de ideia — 23/12/2026

Proposta discutida com Axel. Nome técnico do repositório mantido; nome comercial do bot/site a definir. Sugestões provisórias de Axel: Agenda e Lembrete, ou nome relacionado que transmita facilidade, seja curto, memorável, tenha identidade própria e faça sentido para o profissional e o cliente final. Não há nome definitivo nem verificação de disponibilidade de marca. Não há decisão de iniciar desenvolvimento, contratar hospedagem ou publicar o produto ainda.

### Objetivo e público
- Agenda online com automação de lembretes pelo WhatsApp, inicialmente para profissionais autônomos de beleza (barbeiros, cabeleireiros, manicures), expansível para outros serviços por agendamento.
- Reduzir faltas e facilitar reservas sem obrigar o profissional a instalar outro aplicativo ou abrir o Google Agenda frequentemente.
- Produto digital de assinatura, operação remota, distribuição online sem depender de redes sociais pessoais ou contato presencial. Validar demanda e concorrência antes de investir.

### Fluxo do profissional
- Cadastro e login no site; nome/perfil, número de WhatsApp verificado, horários de atendimento, serviços e duração configurável (ex.: corte 30–40 min, coloração ou progressiva conforme o profissional).
- Vincular uma agenda Google específica pela autorização OAuth do Google. Criar um identificador interno independente de telefone; troca de número exige verificação de identidade.
- Consultar e administrar pelo site ou pelo bot oficial do WhatsApp. Ao enviar “oi”, apresentar menu guiado, opções/botões: novo agendamento, consultar hoje, consultar semana, editar/cancelar, voltar ao menu ou finalizar. Comandos como /agenda são alternativas; não depender de IA generativa para interpretar.
- Nas reservas manuais, o profissional negocia diretamente com o cliente final e depois registra o nome, contato, procedimento, data e hora no bot/site. Confirmar consentimento para lembretes antes de habilitar envio.

### Fluxo do cliente final
- Link público individual do profissional. Cliente escolhe serviço, data e horário entre os livres; informa nome e WhatsApp, e-mail opcional. Não exige cadastro, conta nem senha.
- Mostrar somente disponibilidade pública e informações de serviço; nunca expor nomes, contatos ou compromissos de outros clientes.
- Cada serviço reserva a duração configurada. Revalidar disponibilidade na confirmação; evitar reservas simultâneas e duplicadas; sincronizar site, bot e Google Agenda.
- Lembretes de horário confirmado ao profissional e ao cliente final, de acordo com preferências (ex.: 1h ou 2h antes, possibilidade de dois), plano e número de mensagens disponíveis. Cliente pode confirmar/cancelar e deixar de receber lembretes. Sem anúncios nas mensagens de agendamento.

### Arquitetura proposta
- Site responsivo e API/backend leve. Google Agenda como fonte dos compromissos e histórico, via API e OAuth web. Não é necessário aplicativo instalado; o profissional autoriza acesso no site uma vez, com escopos mínimos; eventual verificação pública do Google deve ser avaliada.
- WhatsApp Business Platform (Cloud API) da Meta: número comercial cadastrado diretamente, webhook de recebimento e API de envio. Sem emulação de WhatsApp Web, login remoto de conta pessoal ou necessidade de manter celular aberto. Usar menus guiados e modelos aprovados para notificações.
- Banco privado para contas, consentimentos, serviços, configurações, identificadores das reservas, status de assinatura e contadores/idempotência de envio. Guardar credenciais OAuth criptografadas e protegidas; jamais em GitHub, Telegram ou código. Consultar dados necessários sob demanda; evitar duplicar histórico ou guardar conversas inteiras. Restringir acesso por profissional e prever revogação/exclusão, retenção mínima e privacidade.
- VagaPilot é referência de automação periódica e economia de infraestrutura, não dependência. Ele usa GitHub Actions e histórico JSON. O serviço de agenda precisa de endpoint HTTPS para webhooks e mecanismo confiável de agendamento; avaliar hospedagem gratuita com limites antes de contratar. Não presumir disponibilidade contínua de GitHub Actions.

### Receita e custos
- Plano gratuito: apenas funcionalidades cujo custo caiba na franquia gratuita disponível, sem subsidiar lembretes diários de todos usuários. Possível demonstração controlada; quantidade não definida.
- Plano pago: mensalidade fixa com quantidade clara de lembretes (profissional e/ou cliente final). Ao chegar ao limite, oferecer pacote adicional opcional, sem cobrança automática surpresa. Plano e limite administrados pelo próprio produto, não pela Meta. Habilitar envios pagos somente após confirmação do pagamento; interromper ao cancelar ou atingir franquia.
- Custo Meta é por mensagem entregue, varia por categoria e mercado. Em 23/12/2026, [documentação oficial de preços](https://developers.facebook.com/documentation/business-messaging/whatsapp/pricing) indica tarifa de utilidade de referência de US$0,0068 para destinatários no Brasil e 1.000 mensagens de serviço gratuitas por mês por número comercial desde 01/10/2026; respostas além dessa franquia e lembretes podem gerar custo. Consulta gratuita precisa ter limite global. Confirmar tabela e moeda vigentes antes do lançamento. Exemplo aproximado para planejarmos: R$0,04 por lembrete => 100 lembretes = R$4, sem hospedagem, taxas, tributos ou margem. Se 100 usuários grátis consomem 30 lembretes mensais cada, R$120 de envio versus R$100 de receita com apenas 5 assinantes de R$20, hipótese não validada. Evitar modelo que perde dinheiro ao crescer.
- Não definidos: valores da assinatura, tamanho dos pacotes, provedor de pagamentos, número de demonstrações e hospedagem. Testar primeiro; sem gasto assumido.

### Evolução posterior (ideias, não escopo inicial)
- Aplicativo móvel somente quando houver recursos, tempo e retorno comercial comprovado; site e WhatsApp primeiro. A meta a longo prazo é reduzir trabalho manual, manter o serviço sustentável e útil aos pequenos empreendedores.
- Mensagem de retorno por intervalo sem visita, configurável por procedimento/nicho, modelos sugeridos, edição e pré-visualização. Essas mensagens podem ser marketing, exigem autorização própria, aprovação de modelo e custo separado; nunca confundir com lembrete de reserva.
- E-mail opcional para lembretes e documentos; automação de pagamentos e extras; nome comercial e identidade visual ainda a decidir.

### Primeira etapa com fim definido (proposta)
- Uma tarde, sem investimento: protótipo com dados fictícios que permita configurar serviço/duração, mostrar horários livres, reservar e consultar sem duplicidade. Simular menu WhatsApp e um lembrete sem enviar mensagem real; verificar se o fluxo é compreensível.
- Depois, validar acesso Google e número de teste Meta separadamente, demonstrar integração autorizada, levantar custos e concorrência, testar interesse de compradores. Só decidir produção, cobranças reais e ampliação quando Axel aprovar. Não prometer venda ou produto comercial completo em uma tarde.
- Regra: definir escopo, esforço, custos, entrega e critério de parar antes de começar. Não transformar em outro projeto indefinido.

Referências: [OAuth de servidor web](https://developers.google.com/identity/protocols/oauth2/web-server?hl=pt-br), [escopos Google Agenda](https://developers.google.com/workspace/calendar/api/auth?hl=pt-br), [WhatsApp Business Platform](https://developers.facebook.com/documentation/business-messaging/whatsapp/overview/), [política de negócios do WhatsApp](https://business.whatsapp.com/policy).
