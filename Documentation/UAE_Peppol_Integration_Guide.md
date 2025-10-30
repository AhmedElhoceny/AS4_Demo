# UAE Peppol E-Invoice Integration Guide

## 📋 Executive Summary

This guide outlines the requirements and implementation steps for integrating with the Peppol Network to send e-invoices to UAE recipients.

## 🇦🇪 UAE Peppol Overview

### **UAE Peppol Authority**
- **Authority**: UAE Ministry of Finance (MOF)
- **Launch**: UAE joined Peppol in 2021
- **Mandate**: Mandatory for B2G transactions, voluntary for B2B
- **Timeline**: Phased implementation ongoing

### **Key Requirements**
1. **Document Format**: UBL 2.1 (Universal Business Language)
2. **Transport Protocol**: AS4 (AS2 deprecated)
3. **Digital Signatures**: Required for message integrity
4. **Participant Identification**: UAE Tax Registration Number (TRN)
5. **Access Point**: Must use certified Peppol Access Point

## 🏗️ Technical Architecture

```
[Your System] → [AS4 Client] → [Peppol Access Point] → [Peppol Network] → [UAE Recipient]
```

### **Components Needed:**

#### 1. **UBL Invoice Generation**
- Format: UBL 2.1 Invoice
- Schema: PEPPOL BIS Billing 3.0
- Validation: Schematron rules
- Customization: UAE-specific extensions

#### 2. **AS4 Message Structure**
```xml
<soap:Envelope>
  <soap:Header>
    <eb:Messaging>
      <eb:UserMessage>
        <eb:MessageInfo>
          <eb:MessageId>uuid</eb:MessageId>
          <eb:Timestamp>2025-10-30T10:00:00Z</eb:Timestamp>
        </eb:MessageInfo>
        <eb:PartyInfo>
          <eb:From>
            <eb:PartyId type="urn:oasis:names:tc:ebcore:partyid-type:unregistered">SENDER_ID</eb:PartyId>
            <eb:Role>http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/initiator</eb:Role>
          </eb:From>
          <eb:To>
            <eb:PartyId type="urn:oasis:names:tc:ebcore:partyid-type:unregistered">RECEIVER_ID</eb:PartyId>
            <eb:Role>http://docs.oasis-open.org/ebxml-msg/ebms/v3.0/ns/core/200704/responder</eb:Role>
          </eb:To>
        </eb:PartyInfo>
        <eb:CollaborationInfo>
          <eb:Service>busdox-docid-qns::urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1</eb:Service>
          <eb:Action>busdox-docid-qns::urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1</eb:Action>
          <eb:ConversationId>uuid</eb:ConversationId>
        </eb:CollaborationInfo>
      </eb:UserMessage>
    </eb:Messaging>
  </soap:Header>
  <soap:Body>
    <!-- UBL Invoice content -->
  </soap:Body>
</soap:Envelope>
```

#### 3. **Participant Identifiers**

**UAE Format:**
- **Scheme**: `0195` (UAE Tax Registration Number)
- **Format**: `0195:123456789012345`
- **Example**: `0195:123456789012345`

**International Formats:**
- **GLN**: `0088:1234567890123`
- **DUNS**: `0060:123456789`
- **Company Registration**: Country-specific

## 📄 Document Types & Processes

### **1. Invoice (UBL)**
- **Process**: `urn:fdc:peppol.eu:2017:poacc:billing:01:1.0`
- **Document**: `urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1`

### **2. Credit Note (UBL)**
- **Process**: `urn:fdc:peppol.eu:2017:poacc:billing:01:1.0`
- **Document**: `urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2::CreditNote##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1`

## 🔐 Security Requirements

### **Digital Signatures**
1. **Message Level**: AS4 message signing
2. **Document Level**: UBL document signing (optional but recommended)
3. **Certificate**: Must be from trusted CA
4. **Algorithm**: RSA-SHA256 or ECDSA-SHA256

### **Encryption**
- **Transport**: TLS 1.2+ required
- **Message**: AS4 message encryption (optional)

## 🌐 Service Discovery

### **SMP (Service Metadata Publisher)**
- **UAE SMP**: `https://smp.peppolae.gov.ae`
- **Purpose**: Discover recipient endpoints and capabilities
- **Query Format**: `https://smp.peppolae.gov.ae/{participant-id}/services/{document-id}`

### **Example SMP Lookup:**
```
GET https://smp.peppolae.gov.ae/0195:123456789012345/services/busdox-docid-qns::urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1
```

## 🏢 Access Point Options

### **Option 1: Certified Access Point Provider**
**Recommended for most businesses**

**UAE Providers:**
- **Government**: UAE Peppol Portal
- **Commercial**: Various certified providers
- **Benefits**: No certification overhead, faster setup
- **Cost**: Monthly/transaction fees

### **Option 2: Become Certified Access Point**
**For large enterprises/service providers**

**Requirements:**
- Technical certification
- Conformance testing
- Ongoing compliance
- Significant investment

## 📊 Implementation Phases

### **Phase 1: UBL Invoice Support** ⭐ *Next Priority*
- [ ] UBL 2.1 schema integration
- [ ] UAE-specific customizations
- [ ] Validation engine
- [ ] Test invoice generation

### **Phase 2: Enhanced AS4**
- [ ] Peppol AS4 profile compliance
- [ ] Digital signature support
- [ ] Message encryption
- [ ] Error handling enhancement

### **Phase 3: Service Discovery**
- [ ] SMP client implementation
- [ ] Participant lookup
- [ ] Endpoint discovery
- [ ] Capability matching

### **Phase 4: Production Integration**
- [ ] Access Point selection/certification
- [ ] Production testing
- [ ] Monitoring & logging
- [ ] Error recovery

## 🧪 Testing Strategy

### **Test Environments:**
1. **Development**: Local UBL validation
2. **Peppol Test**: OpenPeppol test network
3. **UAE Test**: MOF test environment
4. **Production**: Live Peppol network

### **Test Cases:**
- [ ] UBL validation
- [ ] AS4 message structure
- [ ] Digital signatures
- [ ] SMP discovery
- [ ] End-to-end delivery
- [ ] Error scenarios

## 📚 Key Resources

- **Peppol Specifications**: https://peppol.eu/library/
- **UBL 2.1 Schemas**: https://docs.oasis-open.org/ubl/
- **UAE MOF Portal**: https://www.mof.gov.ae/
- **OpenPeppol**: https://openpeppol.org/
- **AS4 Profile**: Peppol AS4 Profile v2.0

## 🎯 Next Steps

1. **Implement UBL Invoice Format** (Start here)
2. **Enhance AS4 for Peppol Compliance**
3. **Add Digital Signatures**
4. **Integrate SMP Discovery**
5. **Choose Access Point Strategy**

---

*This guide provides the foundation for UAE Peppol integration. Each phase will be detailed in separate implementation guides.*