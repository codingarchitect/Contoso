The fluent validations that define the validation rules are defined at the service poackage level. Because of this, let's say we need to define a min length and max length validation against a field - this needs to be defined multiple times for each command. For a simple entity this looks fine. The Create and Update commands both need this defined - twice seems ok. But for a bit more involved scenarios like 
- We have Contact, Customer and Supplier entities
- Customer can have a PrimaryContact and an AlternateContact
- Supplier can have a PrimaryContact and an AlternateContact
- CQRS style commands are generated for Customer, Supplier and Contact
- The Create and Update Commands for Customer and Supplier also include the Primary and Secondary Conact data in the payload.
- Now the Max length and Min Length Validations for Conact's FirstName needs to be defined in the following Commands / Dtos
    - CreateContactCommand
    - UpdateContactCommand
    - CreateCustomerCommandAlternateContactDto
    - UpdateCustomerCommandAlternateContactDto
    - CreateSupplierCommandAlternateContactDto
    - UpdateSupplierCommandAlternateContactDto

The validation model is now duplicated in 6 places.
- Can this be avoided?
- Is there a way to define this on the entity / domain package level instead?