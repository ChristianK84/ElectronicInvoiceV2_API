# CONTEXTO PROYECTO — ElectronicInvoiceV2_API

## Descripción General

**ElectronicInvoiceV2_API** es una API REST en **.NET 8** (ASP.NET Core Web API) para el sistema de facturación electrónica (CFDI) de **Strattec de México**. Es la evolución/modernización del sistema legacy **CFDI40_SSC_MPrince** (ASP.NET WebForms .NET Framework 4.0).

**Objetivo:** Migrar el sistema de facturación electrónica de un monolito WebForms a una arquitectura API + frontend Angular moderno.

---

## Proyectos Relacionados

| Proyecto | Ruta | Descripción |
|---|---|---|
| **API Nueva (ESTE)** | `C:\Users\CRamos.SPA09NMW000102\Documents\GitHub\ElectronicInvoiceV2_API` | API REST .NET 8 — migración en progreso |
| **Sistema Original** | `C:\software\CFDI40_SSC_MPrince` | WebForms .NET 4.0 — sistema legacy en producción |

---

## Arquitectura del Proyecto Nuevo (API)

### Stack Técnico
- **Framework:** .NET 8.0 (Microsoft.NET.Sdk.Web)
- **ORM:** Dapper 2.1.66 (micro-ORM, SQL crudo, sin Entity Framework)
- **Auth:** Custom token-based (Bearer token en tabla `useraccesstoken`)
- **Email:** MailKit 4.13.0 + API externa (`IBM_TransferQuery_API`)
- **SFTP:** SSH.NET 2024.2.0 (codeado pero deshabilitado)
- **AS400:** ODBC + IBM.Data.DB2.iSeries 7.1.0
- **Swagger:** Swashbuckle 6.4.0 (solo en Development)

### Estructura de Carpetas
```
Controllers/
  EmbarquesController.cs   — CRUD packing lists, part numbers destino
  FinancesController.cs    — Complementos de pago, facturas, ZIP upload
  UsuarioController.cs     — Login AD + LDAP
Helpers/
  EmbarquesHelper.cs       — Lógica de embarques (static)
  FinancesHelper.cs        — Lógica de finanzas/complementos (static)
  AuxiliarHelper.cs        — ZIP, SFTP, TXT writer, validaciones (static)
  MailHelper.cs            — Envío de correos (static)
  UserHelper.cs            — Validación tokens y usuarios (static)
Middleware/
  TokenAuthenticationMiddleware.cs — Auth por Bearer token
Models/
  DataAccess.cs            — Capa de acceso a datos (SQL Server + AS400)
  ComplementoDTO.cs        — DTO para complementos de pago
  Factura.cs               — Modelo de factura (CFDI)
  PaymentLayoutDetails.cs  — Tablas plydetails/plyheader/plyamount
  CustomerInfo.cs          — Información de clientes
  CFDI.cs, CPNumber.cs, EmbarquesHelper.cs, FTPCompany.cs,
  PackingList.cs, PartNumberDestine.cs, SmtpSettings.cs, User.cs
```

### Bases de Datos
- **SQL Server `Finances`** — ~30+ tablas (principal)
- **AS400 / IBM iSeries** (`10.16.12.52`) — ODBC: costos y unidades de medida
- Sin migraciones ni seed data

### Subsidiarias (multi-company)
Cada subsidiaria tiene sus propias tablas:
- **ADAC** — `plyheaderadac`, `plydetailsadac`, `plydetailrelsadac`, `cpnumberadac`
- **SPA** — `plyheaderspa`, `plydetailsspa`, `plydetailrelsspa`, `cpnumberspa`
- **SDM** — `plyheadersdm`, `plydetailssdm`, `plydetailrelssdm`, `cpnumbersdm`

---

## Flujo Principal: Complemento de Pago (Nuevo)

1. `POST /api/Finances/uploadZIPFile` — Subir ZIP con XMLs de facturas CFDI 4.0
2. El sistema extrae los XMLs, parsea emisor, receptor, UUID, conceptos, impuestos
3. Valida contra BD (compañía fiscal, cliente)
4. Arma un `ComplementoDTO` con los datos fiscales
5. `POST /api/Finances/enviarComplementoDTO` — Recibe el DTO completo
6. Genera folio CP secuencial por subsidiaria
7. Inserta en tablas `plyheader*`, `plydetails*`, `plydetailrels*`
8. Registra en `paymentctrl` y `cpnumber*`
9. Genera archivo TXT (layout tab-separated propietario)
10. Envía correo con el TXT adjunto (SFTP codeado pero **deshabilitado**)

---

## Endpoints Principales

### UsuarioController (`/api/Usuario`) — [AllowAnonymous]
- `POST LoginAD` — Login contra Active Directory (`strattec.com`)
- `POST Login` — Login LDAP legacy (Novell)

### EmbarquesController (`/api/Embarques`) — [Authorize]
- `GET getReferenceList` — Status de packing lists
- `GET getPackingList` — Packing list por referencia
- `GET getPackingListByID` — Packing list individual
- `POST updatePackingList` — Actualizar
- `GET deletePackingList` — Eliminar
- `GET getCompanies` — Compañías disponibles
- `GET getPartNumberDestine` — Part numbers por compañía
- `POST AddUpdatePartNumberDestine` — Upsert part number
- `GET enablePartNumberDestine / disablePartNumberDestine`
- `GET getPackingListCostUM` — Costo/UM desde AS400
- `GET updatePackingListCostUM` — **(PENDIENTE/incompleto)**

### FinancesController (`/api/Finances`) — [Authorize]
- `GET getListCustomerInvoice` — Lista de facturas de clientes tipo 'C'
- `POST validarFactura` — **(STUB/pendiente)**
- `POST uploadZIPFile` — Subir ZIP con XMLs
- `POST enviarComplementoDTO` — Procesar complemento de pago

---

## Diferencias Clave con el Sistema Original

| Aspecto | Original (WebForms) | Nueva API |
|---|---|---|
| **Framework** | .NET Framework 4.0 | .NET 8.0 |
| **UI** | ASP.NET WebForms + Telerik + Obout | Sin UI — API REST (Angular frontend) |
| **Autenticación** | Session + LDAP directo | Bearer tokens (stateless) |
| **Estado** | Heavy Session[] (frágil) | Stateless (DTOs por request) |
| **Data Access** | ADO.NET crudo + ActiveRecord | Dapper centralizado en `DataAccess` |
| **Transferencia** | SFTP a SERES/e-Mexico | Email (SFTP pendiente) |
| **CFDI** | 3.2 y 4.0 | 4.0 (namespace `cfd/4`) |
| **Multi-company** | Bases de datos separadas | Tablas separadas misma BD |
| **SQL Injection** | Múltiples vulnerabilidades | Dapper parametrizado |
| **Email** | SMTP directo | MailKit + API externa |
| **Pruebas** | No tiene | No tiene aún |

---

## Deuda Técnica y Pendientes (API Nueva)

1. `updatePackingListCostUM` en EmbarquesHelper — implementación incompleta
2. `validarFactura` en FinancesController — solo stub
3. SFTP comentado/deshabilitado — código existe pero no se usa
4. Sin pruebas unitarias ni de integración
5. Helpers estáticos (sin DI) — difícil testear
6. Credenciales en texto plano en `appsettings.json`
7. CORS completamente abierto (`AllowAnyOrigin` con credenciales)
8. Sin CI/CD (carpeta `.github/workflows` vacía)
9. `WeatherForecastController` — scaffold de template no removido

---

## Módulos del Sistema Original (WebForms)

El sistema original en `C:\software\CFDI40_SSC_MPrince` incluye estos módulos:

### App_Code/cs (Helpers de negocio)
- `Util.cs` (1369 líneas) — SFTP, Excel, AS400 auth, números a letra
- `Calculations.cs` — Cálculos fiscales (IVA, Neto, Bruto)
- `customerinvoice.cs` / `customerinvoices.cs` — CRUD de clientes
- `fiscalcompany.cs` / `FiscalCompanies.cs` — Datos fiscales por compañía
- `ExceptionApp.cs` — Logger de errores a BD
- `Email.cs` — SMTP básico

### Site_Finances (Módulo principal)
- `ComplentPayment.aspx` (4176 líneas) — **Pantalla core de complementos de pago**
- `frmCustomer.aspx` — Mantenimiento de clientes
- `frmCompanyStrattec.aspx` — Datos de compañías
- `frmConsulta.aspx` — Consulta de facturas
- `frmReInvoice.aspx` — Refacturación (notas de crédito)
- `frmReplacementInvoicing.aspx` — Facturas de reemplazo
- `frmforeingtrade.aspx` — Complemento de comercio exterior
- `frmConstanciaISR.aspx` — Constancia de ISR
- `frmMaintenancePayment.aspx` — Catálogo de formas de pago
- `frmReports.aspx` — Reportes
- `frmWriteFile.aspx` — Escritura de archivos TXT

### Shipments (Módulo de embarques)
- `frmPackingList.aspx` — CRUD packing lists
- `frmPartnumberDestine.aspx` — Part numbers por destino
- `frmGenerateShipments.aspx` — Generación de embarques
- `frmSendShipments.aspx` — Envío de embarques

---

## Notas de Dominio

- **CFDI:** Comprobante Fiscal Digital por Internet (factura electrónica mexicana)
- **Complemento de Pago:** Documento fiscal que registra los pagos asociados a facturas
- **SAT:** Servicio de Administración Tributaria (tax authority mexicano)
- **UUID:** Identificador único universal del CFDI (del Timbre Fiscal Digital)
- **RFC:** Registro Federal de Contribuyentes (tax ID mexicano)
- **Forma de Pago:** Catálogo SAT (01=Efectivo, 02=Cheque, 03=Transferencia, 04=Tarjeta)
- **Método de Pago:** PUE (Pago en una sola exhibición) o PPD (Pago en parcialidades)
- **ObjetoImp:** Objeto del impuesto (01=No objeto, 02=Sí objeto, 03=Sí objeto y no obligado)
- **ADI:** Acuerdo de Intercambio de Información (documentos relacionados en complementos)
- **Tipo de Comprobante:** I=Ingreso, E=Egreso, P=Pago, N=Nómina, T=Traslado
- **Exportación:** 01=No aplica, 02=Definitiva, 03=Temporal, 04=Definitiva clave A1
- **Nomenclatura de subsidiarias:** ADAC, SPA, SDM (divisiones de Strattec)

---

## Reglas de Contexto

1. Este archivo es la fuente de verdad del proyecto
2. Nunca asumir información que no esté aquí o en la conversación actual
3. SIEMPRE que el usuario mencione algo nuevo e importante, debo sugerir agregarlo a este archivo
4. El proyecto original en `C:\software\CFDI40_SSC_MPrince` es referencia obligada para entender la lógica de negocio
5. La API nueva es una migración/mejora — no un rewrite desde cero
6. Ser proactivo: preguntar cuando falte información, mantener consistencia
