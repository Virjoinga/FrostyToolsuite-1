using LevelEditorPlugin.Library;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[EntityBinding(DataType = "TransformBuilderEntityData")]
	public class TransformBuilderEntity : LogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => "TransformBuilder";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("Left", Direction.In),
				new ConnectionDesc("Up", Direction.In),
				new ConnectionDesc("Forward", Direction.In),
				new ConnectionDesc("Trans", Direction.In),
				new ConnectionDesc("Transform", Direction.Out)
			};
		}

		public TransformBuilderEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}

