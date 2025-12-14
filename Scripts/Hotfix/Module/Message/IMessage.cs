using Google.Protobuf;

namespace ETHotfix
{
	public interface IMessage: Google.Protobuf.IMessage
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
		
		public void MergeFrom(CodedInputStream input)
		{
			throw new System.NotImplementedException();
		}

		public void WriteTo(CodedOutputStream output)
		{
			throw new System.NotImplementedException();
		}

		public int CalculateSize()
		{
			throw new System.NotImplementedException();
		}
	}
}