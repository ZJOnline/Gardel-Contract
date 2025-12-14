namespace ETModel
{
	public interface IMessage
	{
	}
	
	public interface IRequest: IMessage
	{

	}

	public interface IResponse : IMessage
	{

	}

	public class ResponseMessage : IResponse
	{
		public int Error { get; set; }
		public string Message { get; set; }
		public int RpcId { get; set; }
	}
}