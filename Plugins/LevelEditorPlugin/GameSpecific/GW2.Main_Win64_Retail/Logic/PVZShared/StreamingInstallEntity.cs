using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW2
{
	[EntityBinding(DataType = "StreamingInstallEntityData")]
	public class StreamingInstallEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "StreamingInstall";

		public StreamingInstallEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

