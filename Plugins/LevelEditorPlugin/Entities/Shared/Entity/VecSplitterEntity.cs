using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "VecSplitterEntityData")]
	public class VecSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "VecSplitter";
		public override dynamic Realm => Data.Realm;

		public VecSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

