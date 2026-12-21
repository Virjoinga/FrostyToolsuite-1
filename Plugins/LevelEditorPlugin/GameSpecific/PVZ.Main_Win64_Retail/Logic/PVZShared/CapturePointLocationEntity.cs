using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "CapturePointLocationEntityData")]
	public class CapturePointLocationEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "CapturePointLocation";

		public CapturePointLocationEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

