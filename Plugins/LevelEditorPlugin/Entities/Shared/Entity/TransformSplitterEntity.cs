using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformSplitterEntityData")]
	public class TransformSplitterEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformSplitter";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Transform", Direction.In),
				new ConnectionDesc("Right", Direction.Out),
				new ConnectionDesc("Up", Direction.Out),
				new ConnectionDesc("Forward", Direction.Out),
				new ConnectionDesc("Trans", Direction.Out)
			};
		}

		public TransformSplitterEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

