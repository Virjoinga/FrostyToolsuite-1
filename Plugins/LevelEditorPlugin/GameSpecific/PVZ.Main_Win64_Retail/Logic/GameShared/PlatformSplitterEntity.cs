using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities.GW1
{
	[EntityBinding(DataType = "PlatformSplitterEntityData")]
	public class PlatformSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "PlatformSplitter";
		public override dynamic Realm => Data.Realm;

		public PlatformSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

