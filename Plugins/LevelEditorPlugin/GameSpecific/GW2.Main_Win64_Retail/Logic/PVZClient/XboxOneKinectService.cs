using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "XboxOneKinectServiceData")]
	public class XboxOneKinectService : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "XboxOneKinectService";

		public XboxOneKinectService(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

