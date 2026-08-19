namespace TripService.Application.Exceptions;

public class TripNotFoundException : Exception
{
    public TripNotFoundException() : base("Viagem não encontrada.") { }
}

public class NotTripParticipantException : Exception
{
    public NotTripParticipantException() : base("Você não participa desta viagem.") { }
}

public class NotTripAdminException : Exception
{
    public NotTripAdminException() : base("Somente quem criou o evento pode excluí-lo ou administrá-lo.") { }
}

public class CannotRemoveLastAdminException : Exception
{
    public CannotRemoveLastAdminException() : base("A viagem precisa de ao menos um administrador.") { }
}

public class ParticipantNotFoundException : Exception
{
    public ParticipantNotFoundException() : base("Participante não encontrado nesta viagem.") { }
}

public class InvalidInvitationException : Exception
{
    public InvalidInvitationException() : base("Convite inválido, expirado ou já utilizado.") { }
}

public class AlreadyParticipantException : Exception
{
    public AlreadyParticipantException() : base("Este usuário já participa da viagem.") { }
}

public class SelfInvitationException : Exception
{
    public SelfInvitationException() : base("Você não pode convidar a si mesmo.") { }
}

public class NotificationNotFoundException : Exception
{
    public NotificationNotFoundException() : base("Notificação não encontrada.") { }
}
