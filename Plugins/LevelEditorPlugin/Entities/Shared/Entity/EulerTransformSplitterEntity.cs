using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "EulerTransformSplitterEntityData")]
	public class EulerTransformSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "EulerTransformSplitter";
		public override dynamic Realm => Data.Realm;

		public EulerTransformSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

