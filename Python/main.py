from abc import ABC, abstractmethod
from dataclasses import dataclass
from uuid import uuid4

@dataclass(frozen=True)
class Customer:
    id: str
    name: str

@dataclass(frozen=True)
class SupportAgent:
    id: str
    name: str

class Ticket(ABC):
    def __init__(self, title, customer):
        if not title.strip():
            raise ValueError('Title is required')
        self._id = str(uuid4())
        self._title = title
        self._customer = customer
        self.__status = 'Open'
        self.__agent = None

    @property
    def id(self): return self._id
    @property
    def status(self): return self.__status
    @property
    def agent(self): return self.__agent

    def assign(self, agent):
        if self.status == 'Resolved':
            raise ValueError('Resolved ticket cannot be assigned')
        self.__agent = agent
        self.__status = 'Assigned'

    def resolve(self):
        if self.status != 'Assigned':
            raise ValueError('Ticket must be assigned first')
        self.__status = 'Resolved'

    @abstractmethod
    def resolution_hours(self): pass

    def summary(self):
        return f'{self.id} | {self._title} | {self._customer.name} | {self.status} | SLA: {self.resolution_hours()}h | Agent: {self.agent.name if self.agent else "Unassigned"}'

class IncidentTicket(Ticket):
    def __init__(self, title, customer, priority):
        super().__init__(title, customer)
        if priority not in ('High', 'Medium', 'Low'):
            raise ValueError('Invalid priority')
        self._priority = priority

    def resolution_hours(self):
        return {'High': 4, 'Medium': 8, 'Low': 24}[self._priority]

class ServiceRequest(Ticket):
    def resolution_hours(self): return 48

class ServiceDesk:
    def __init__(self): self.__tickets = {}
    def register(self, ticket):
        if ticket.id in self.__tickets: raise ValueError('Duplicate ticket')
        self.__tickets[ticket.id] = ticket
    def assign(self, ticket_id, agent): self.__tickets[ticket_id].assign(agent)
    def resolve(self, ticket_id): self.__tickets[ticket_id].resolve()
    def show(self):
        for ticket in self.__tickets.values(): print(ticket.summary())

def main():
    customer = Customer('C001', 'Alex')
    agent = SupportAgent('A001', 'Sam')
    desk = ServiceDesk()
    incident = IncidentTicket('CRM unavailable', customer, 'High')
    request = ServiceRequest('Request software access', customer)
    for ticket in (incident, request): desk.register(ticket)
    print('Initial tickets:'); desk.show()
    desk.assign(incident.id, agent)
    desk.resolve(incident.id)
    desk.assign(request.id, agent)
    print('\nUpdated tickets:'); desk.show()
    try: desk.resolve(incident.id)
    except ValueError as error: print('Validation:', error)

if __name__ == '__main__': main()
